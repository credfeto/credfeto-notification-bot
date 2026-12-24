# Build context is the published Native AOT output folder (dotnet publish -r linux-x64), not the repository root
FROM gcr.io/distroless/cc-debian13@sha256:d3060f1f46d2e4b2e11b5dfc1244df4402ec9f3e3cc2ecca5eae6bd1ee76890a

# distroless cc ships no ICU libraries; the binary is also built with InvariantGlobalization
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=true

WORKDIR /usr/src/app

# Bundle App Source
COPY Credfeto.Notification.Bot.Server .
COPY appsettings.json .

# Same uid/gid as the other credfeto .NET service images
USER 1654:1654

# Fail the image build, not production, if the binary cannot start in this runtime base
# (glibc, OpenSSL or DI problems). Exec form: the distroless image has no shell.
RUN [ "/usr/src/app/Credfeto.Notification.Bot.Server", "--self-test" ]

# Nothing is exposed: plain HTTP on 8080 listens on loopback only, for the health check below
ENTRYPOINT [ "/usr/src/app/Credfeto.Notification.Bot.Server" ]

# Perform a healthcheck.  note that ECS ignores this, so this is for local development
HEALTHCHECK --interval=5s --timeout=2s --retries=3 --start-period=5s CMD [ "/usr/src/app/Credfeto.Notification.Bot.Server", "--health-check", "http://127.0.0.1:8080/ping?source=docker" ]
