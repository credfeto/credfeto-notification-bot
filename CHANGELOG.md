# Changelog
All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

<!--
Please ADD ALL Changes to the UNRELEASED SECTION and not a specific release
-->

## [Unreleased]
### Security
### Added
### Fixed
### Changed
- Publish the server as Native AOT on distroless Debian as uid 1654, with a --health-check mode
- Dependencies - Updated Credfeto.Enumeration to 1.2.175.2775
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.159.2045
- Dependencies - Updated Roslynator.Analyzers to 5.1.0
- Dependencies - Updated Credfeto.Services.Startup to 1.1.182.2496
- Dependencies - Updated FunFair.Test.Source.Generator to 6.4.8.3147
- Dependencies - Updated Credfeto.Database to 1.2.250.3186
- Dependencies - Updated Meziantou.Analyzer to 3.0.362
- Target linux-x64 only so restore no longer downloads other platforms' runtime packs
- Replaced StronglyTypedId generated Streamer and Viewer types with hand-written record structs
- Dependencies - Updated FunFair.Test to 6.4.8.3147
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.33.2891
### Deprecated
### Removed
- Unused TwitchLib.PubSub registration and System.Interactive.Async dependency
### Deployment Changes

<!--
Releases that have at least been deployed to staging, BUT NOT necessarily released to live.  Changes should be moved from [Unreleased] into here as they are merged into the appropriate release branch
-->

## [0.0.281] - 2026-12-10
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.249.3124
- Dependencies - Updated Credfeto.Enumeration to 1.2.173.2738
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 18.13.4
- Dependencies - Updated Credfeto.Services.Startup to 1.1.179.2460
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.156.2005
- Dependencies - Updated Meziantou.Analyzer to 3.0.350

## [0.0.280] - 2026-12-09
### Changed
- Dependencies - Updated Meziantou.Analyzer to 3.0.346
- SDK - Updated DotNet SDK to 11.0.101

## [0.0.279] - 2026-12-09
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.248.3105
- Dependencies - Updated Credfeto.Enumeration to 1.2.172.2720

## [0.0.278] - 2026-12-07
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.155.1981
- Dependencies - Updated Credfeto.Services.Startup to 1.1.178.2436

## [0.0.277] - 2026-12-05
### Changed
- Dependencies - Updated xunit.analyzers to 2.4.0
- Dependencies - Updated xunit.v3 to 4.0.4
- Dependencies - Updated Credfeto.Enumeration to 1.2.171.2685
- Dependencies - Updated Credfeto.Database to 1.2.247.3072

## [0.0.276] - 2026-12-04
### Changed
- Dependencies - Updated Serilog.Extensions.Logging to 11.0.1
- Dependencies - Updated Serilog.Sinks.Console to 6.1.2
- Dependencies - Updated Serilog.Sinks.Debug to 3.0.1
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.154.1946
- Dependencies - Updated Credfeto.Services.Startup to 1.1.177.2401

## [0.0.275] - 2026-12-04
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.246.3051
- Dependencies - Updated SonarAnalyzer.CSharp to 10.38.0.16364

## [0.0.274] - 2026-12-03
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.245.3048
- Dependencies - Updated Credfeto.Enumeration to 1.2.170.2667

## [0.0.273] - 2026-12-02
### Changed
- Dependencies - Updated Credfeto.Services.Startup to 1.1.176.2386
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.153.1931

## [0.0.272] - 2026-12-02
### Changed
- Dependencies - Updated Meziantou.Analyzer to 3.0.344
- Dependencies - Updated Credfeto.Enumeration to 1.2.169.2661
- Dependencies - Updated Credfeto.Database to 1.2.244.3043

## [0.0.271] - 2026-12-01
### Changed
- Dependencies - Updated Meziantou.Analyzer to 3.0.343
- Dependencies - Updated Credfeto.Database to 1.2.243.3033
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.152.1921
- Dependencies - Updated Credfeto.Services.Startup to 1.1.175.2376

## [0.0.270] - 2026-11-29
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.242.3025
- Dependencies - Updated Credfeto.Enumeration to 1.2.168.2647

## [0.0.269] - 2026-11-29
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.241.3019
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.151.1912
- Dependencies - Updated Credfeto.Services.Startup to 1.1.174.2367

## [0.0.268] - 2026-11-28
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.240.3016
- Dependencies - Updated Credfeto.Enumeration to 1.2.167.2641

## [0.0.267] - 2026-11-27
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.150.1907
- Dependencies - Updated Credfeto.Services.Startup to 1.1.173.2362

## [0.0.266] - 2026-11-26
### Changed
- Removed the hand-written cache and ICurrentTimeSource dependency from Twitch UserInfoService (#302)
- Dependencies - Updated Credfeto.Database to 1.2.239.2999
- Dependencies - Updated Credfeto.Enumeration to 1.2.166.2629

## [0.0.265] - 2026-11-25
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.238.2992
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.149.1891
- Dependencies - Updated Credfeto.Services.Startup to 1.1.172.2347
### Removed
- Removed unused Credfeto.Random package and AddRandomNumbers registration

## [0.0.264] - 2026-11-24
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.237.2983
- Dependencies - Updated Credfeto.Enumeration to 1.2.165.2617

## [0.0.263] - 2026-11-24
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.148.1882
- Dependencies - Updated Credfeto.Services.Startup to 1.1.171.2338

## [0.0.262] - 2026-11-23
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.164.2610
- Dependencies - Updated Meziantou.Analyzer to 3.0.342
- Dependencies - Updated Credfeto.Database to 1.2.236.2978

## [0.0.261] - 2026-11-22
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.235.2974

## [0.0.260] - 2026-11-22
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.32.2718
- Dependencies - Updated Credfeto.Database to 1.2.234.2971
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.147.1876
- Dependencies - Updated Credfeto.Services.Startup to 1.1.170.2332

## [0.0.259] - 2026-11-21
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.233.2966
- Dependencies - Updated Credfeto.Enumeration to 1.2.163.2606

## [0.0.258] - 2026-11-20
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.146.1868
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.31.2712
- Dependencies - Updated SonarAnalyzer.CSharp to 10.37.0.15768
- Dependencies - Updated Credfeto.Services.Startup to 1.1.169.2324

## [0.0.257] - 2026-11-20
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.162.2599

## [0.0.256] - 2026-11-19
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.30.2708
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.145.1863
- Dependencies - Updated Credfeto.Services.Startup to 1.1.168.2319

## [0.0.255] - 2026-11-18
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.161.2590
- Dependencies - Updated Serilog.Extensions.Logging to 11.0.0
- Dependencies - Updated Credfeto.Database to 1.2.232.2930
- Validated options - FluentValidation replaced by source-generated options with ValidateOnStart
- Dependencies - Twitch channel lookup retry moved to a Polly v8 ResiliencePipeline; Polly.Core 8.9.1
- Twitch - removed redundant ArgumentNullException constructor guards covered by nullable types
### Removed
- Removed HttpPolicyExtensions, no longer used now that resilience comes from Polly v8 pipelines

## [0.0.254] - 2026-11-18
### Added
- Server `--self-test` switch checks the binary can start without opening ports; run in Docker build
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.232.2930
### Removed
- Removed the assembly-level code analysis suppression from the Mocks project

## [0.0.253] - 2026-11-17
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.29.2704
- Dependencies - Updated Credfeto.Database to 1.2.231.2927
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.144.1853
- Dependencies - Updated Credfeto.Random to 1.0.170.2318
- Dependencies - Updated Credfeto.Services.Startup to 1.1.167.2310

## [0.0.252] - 2026-11-16
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.230.2918
- Dependencies - Updated Credfeto.Enumeration to 1.2.160.2579

## [0.0.251] - 2026-11-16
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.143.1843
- Dependencies - Updated Meziantou.Analyzer to 3.0.341
- Dependencies - Updated Credfeto.Random to 1.0.169.2308
- Dependencies - Updated Credfeto.Services.Startup to 1.1.166.2300

## [0.0.250] - 2026-11-15
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.229.2908

## [0.0.249] - 2026-11-15
### Changed
- Target .NET 11 with runtime-async, Docker base 11.0-resolute, removed unneeded DI reference (#288)
- SDK - Updated DotNet SDK to 11.0.100
- Dependencies - Updated SonarAnalyzer.CSharp to 10.36.0.15337
- Dependencies - Updated xunit.analyzers to 2.3.0
- Dependencies - Updated xunit.v3 to 4.0.3
- Dependencies - Updated Polly to 8.9.1
- Dependencies - Updated TwitchLib to 4.0.2
- Dependencies - Updated Meziantou.Analyzer to 3.0.340
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 2.2.0
- Dependencies - Updated Credfeto.Database to 1.2.228.2884
- Dependencies - Updated Credfeto.Enumeration to 1.2.159.2554
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.28.2699

## [0.0.248] - 2026-11-03
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.24.2629
- Dependencies - Updated Credfeto.Database to 1.2.226.2839
- Dependencies - Updated Credfeto.Random to 1.0.168.2242
- Dependencies - Updated Credfeto.Services.Startup to 1.1.165.2234
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.142.1766

## [0.0.247] - 2026-11-02
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.225.2831
- Dependencies - Updated Credfeto.Enumeration to 1.2.157.2500

## [0.0.246] - 2026-11-02
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.141.1746
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.23.2624
- Dependencies - Updated Credfeto.Random to 1.0.167.2222
- Dependencies - Updated Credfeto.Services.Startup to 1.1.164.2212
- Dependencies - Updated Meziantou.Analyzer to 3.0.320

## [0.0.245] - 2026-10-31
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.224.2800
- Dependencies - Updated Credfeto.Enumeration to 1.2.156.2472
- Dependencies - Updated Credfeto.Random to 1.0.166.2205
- Dependencies - Updated TwitchLib to 3.11.0
- Dependencies - Updated Meziantou.Analyzer to 3.0.318

## [0.0.244] - 2026-10-29
### Changed
- Dependencies - Updated FunFair.Test to 6.4.7.2960
- Dependencies - Updated FunFair.Test.Source.Generator to 6.4.7.2960
- Dependencies - Updated Nullable.Extended.Analyzer to 1.19.0
- Dependencies - Updated Polly to 8.9.0

## [0.0.243] - 2026-10-27
### Fixed
- Unit tests no longer hang the test run (time-bounded concurrency test; no real Twitch connection)
- Pre-commit and buildcheck compliance (path separators, IncludeAssets, config binding generator)
### Changed
- Dependencies - Updated Credfeto.Random to 1.0.162.2014
- Dependencies - Updated Credfeto.Enumeration to 1.2.154.2267
- Dependencies - Updated FunFair.Test.Source.Generator to 6.4.6.2749
- Dependencies - Updated System.Reactive to 7.0.0
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.138.1557
- Dependencies - Updated FunFair.Test.Common to 6.4.6.2749
- Dependencies - Updated NSubstitute to 6.2.0
- Dependencies - Updated xunit.v3.mtp-v2 to xunit.v3.aot.mtp-v2 4.0.1
- SDK - Updated DotNet SDK to 10.0.403
- Dependencies - Updated FunFair.Test to 6.4.6.2749
- Dependencies - Updated Credfeto.Database to 1.2.223.2744
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.20.2501
- Dependencies - Updated Meziantou.Analyzer to 3.0.317
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 18.12.1
- Dependencies - Updated Nullable.Extended.Analyzer to 1.18.2
- Dependencies - Updated Roslynator.Analyzers to 5.0.1
- Dependencies - Updated SonarAnalyzer.CSharp to 10.35.0.4138
- Dependencies - Updated xunit.analyzers to 2.2.0
- Dependencies - Updated xunit.v3 to 4.0.2
- Dependencies - Updated Credfeto.Services.Startup to 1.1.162.2130
- Dependencies - Updated Microsoft.Extensions to 10.0.14
- Dependencies - Updated Polly to 8.8.1

## [0.0.242] - 2026-08-23
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.220.2547
- Dependencies - Updated Credfeto.Enumeration to 1.2.152.2216
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.136.1515
- Dependencies - Updated Meziantou.Analyzer to 3.0.177
- Dependencies - Updated Roslynator.Analyzers to 5.0.0
- Dependencies - Updated SonarAnalyzer.CSharp to 10.33.0.1635

## [0.0.241] - 2026-08-21
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.219.2518
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.13.2323
- Dependencies - Updated Meziantou.Analyzer to 3.0.167
- Dependencies - Updated Roslynator.Analyzers to 4.16.1
- Dependencies - Updated SonarAnalyzer.CSharp to 10.32.0.713
- Dependencies - Updated xunit.analyzers to 2.0.0
- Dependencies - Updated xunit.v3 to 4.0.0

## [0.0.240] - 2026-08-19
### Fixed
- UserInfoService caches Twitch user lookups with a TTL and coalesces concurrent lookups per viewer
- Fixed a race in TwitchStreamStatus that could leave a newly-enabled channel permanently unmonitored.
- Jitter calculation no longer allocates a cryptographic RandomNumberGenerator per chat message
- Fixed thread-safety hazard in TwitchInputMessageMatch's regex cache by using a concurrent dictionary
### Changed
- SDK - Updated DotNet SDK to 10.0.400

## [0.0.239] - 2026-07-17
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.218.2504
- Dependencies - Updated Credfeto.Enumeration to 1.2.151.2192
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.135.1491

## [0.0.238] - 2026-07-15
### Fixed
- Increment version after removing unknown Twitch streamer so the next poll refreshes the channel list
- RestoreTwitchChatConnectionWorker now logs and swallows exceptions so failures can't crash the host
- Twitch channel watching now retries transient startup lookup failures instead of skipping it
- Fixed pre-commit baseline failures - newline/whitespace normalization and markdownlint fixes
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.7.2152
- Dependencies - Updated Meziantou.Analyzer to 3.0.122
- Dependencies - Updated FunFair.Test to 6.3.4.2441
- Dependencies - Updated FunFair.Test.Source.Generator to 6.3.4.2441
- Dependencies - Updated SonarAnalyzer.CSharp to 10.29.0.143774
- SDK - Updated DotNet SDK to 10.0.302

## [0.0.237] - 2026-07-08
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.6.2145
- Dependencies - Updated Meziantou.Analyzer to 3.0.121
- Dependencies - Updated SonarAnalyzer.CSharp to 10.28.0.143324
- Dependencies - Updated Credfeto.Random to 1.0.159.1883
- Dependencies - Updated Credfeto.Services.Startup to 1.1.155.1830

## [0.0.236] - 2026-07-04
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.149.2059
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.4.2117
- Dependencies - Updated Meziantou.Analyzer to 3.0.117
- Dependencies - Updated FunFair.Test to 6.3.3.2407
- Dependencies - Updated FunFair.Test.Source.Generator to 6.3.3.2407

## [0.0.235] - 2026-06-28
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.2.2066
- Dependencies - Updated Meziantou.Analyzer to 3.0.114
- Dependencies - Updated Credfeto.Random to 1.0.158.1839
- Dependencies - Updated Credfeto.Services.Startup to 1.1.154.1791

## [0.0.234] - 2026-06-24
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.131.1336

## [0.0.233] - 2026-06-23
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.148.2012
- Dependencies - Updated Meziantou.Analyzer to 3.0.109
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 18.7.23

## [0.0.232] - 2026-06-19
### Fixed
- Updated namespaces for MockBase and AddMockedService following FunFair.Test.Common 6.3.1.2342
### Changed
- Dependencies - Updated Meziantou.Analyzer to 3.0.104
- Dependencies - Updated Credfeto.Random to 1.0.156.1797
- Dependencies - Updated Credfeto.Services.Startup to 1.1.151.1736
- Dependencies - Updated FunFair.Test.Source.Generator to 6.3.1.2342
- Dependencies - Updated Microsoft.Extensions to 10.0.9
- Dependencies - Updated Credfeto.Database to 1.2.213.2307
- Dependencies - Updated Credfeto.Enumeration to 1.2.147.2001
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.130.1322
- Dependencies - Updated FunFair.Test.Common to 6.3.1.2342

## [0.0.231] - 2026-06-12
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.145.1962
- Dependencies - Updated Meziantou.Analyzer to 3.0.102

## [0.0.230] - 2026-06-10
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.210.2221
- SDK - Updated DotNet SDK to 10.0.301

## [0.0.229] - 2026-06-09
### Added
- Tests for Credfeto.Notification.Bot.Twitch.Models to achieve 100% code coverage
- Added unit test project for Credfeto.Notification.Bot.Server achieving 100% code coverage
- Tests for Credfeto.Notification.Bot.Twitch.DataTypes - Streamer, Viewer, TwitchUser and mappers
- Increased code coverage for Credfeto.Notification.Bot.Twitch to 100%
- Tests to increase code coverage to 100% for Credfeto.Notification.Bot.Shared
### Fixed
- Fixed build errors caused by breaking API changes in TwitchLib.Client 4.0.1
- Fixed missing PublishAot setting in server project
- Fixed missing UnitTests.props import in mocks project
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.144.1906
- Dependencies - Updated Credfeto.Random to 1.0.154.1739
- Dependencies - Updated Credfeto.Services.Startup to 1.1.149.1669
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.127.1265
- Dependencies - Updated Meziantou.Analyzer to 3.0.100
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.1.2035
- Dependencies - Updated TwitchLib to 4.0.1
- Removed InternalsVisibleTo and made internal types public to comply with FFS0051

## [0.0.228] - 2026-05-28
### Changed
- Dependencies - Updated Philips.CodeAnalysis.DuplicateCodeAnalyzer to 2.0.0
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 2.0.0
- Dependencies - Updated Mediator to 3.0.2
- Dependencies - Updated Serilog.Extensions.Logging to 10.0.0
- Dependencies - Updated System.Interactive.Async to 7.0.1
- Dependencies - Updated Credfeto.Date to 1.1.151.1695
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.125.1199
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.0.1978
- Dependencies - Updated FunFair.Test.Common to 6.2.25.2243
- Dependencies - Updated FunFair.Test.Source.Generator to 6.2.25.2243
- Dependencies - Updated Microsoft.Extensions to 10.0.8
- Dependencies - Updated Credfeto.Enumeration to 1.2.143.1876
- SDK - Updated DotNet SDK to 10.0.300
- Dependencies - Updated Meziantou.Analyzer to 3.0.96
- Dependencies - Updated SonarAnalyzer.CSharp to 10.27.0.140913
- Dependencies - Updated Credfeto.Database to 1.2.209.2134
- Dependencies - Updated Credfeto.Random to 1.0.152.1703
- Dependencies - Updated Credfeto.Services.Startup to 1.1.147.1632

## [0.0.227] - 2026-03-28
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.140.1751
- Dependencies - Updated Figgle to 0.6.6
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.36.1750
- Dependencies - Updated Meziantou.Analyzer to 3.0.24
- Dependencies - Updated SonarAnalyzer.CSharp to 10.21.0.135717
- Dependencies - Updated Credfeto.Date to 1.1.148.1619
- Dependencies - Updated Credfeto.Random to 1.0.147.1581
- Dependencies - Updated Credfeto.Services.Startup to 1.1.142.1510

## [0.0.226] - 2026-03-14
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.138.1737

## [0.0.225] - 2026-03-12
### Changed
- SDK - Updated DotNet SDK to 10.0.200

## [0.0.224] - 2026-03-10
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.204.1980
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.121.1094
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.34.1724
- Dependencies - Updated Meziantou.Analyzer to 3.0.19

## [0.0.223] - 2026-03-04
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.203.1974
- Dependencies - Updated Credfeto.Enumeration to 1.2.137.1722

## [0.0.221] - 2026-02-23
### Changed
- Dependencies - Updated AsyncFixer to 2.1.0
- Dependencies - Updated Credfeto.Database to 1.2.202.1950
- Dependencies - Updated Credfeto.Enumeration to 1.2.135.1701
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.119.1070
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.32.1699
- Dependencies - Updated Meziantou.Analyzer to 2.0.299
- Dependencies - Updated Roslynator.Analyzers to 4.15.0
- Dependencies - Updated SonarAnalyzer.CSharp to 10.19.0.132793
- Dependencies - Updated xunit.analyzers to 1.27.0
- Dependencies - Updated xunit.v3 to 3.2.2
- SDK - Updated DotNet SDK to 10.0.103

## [0.0.220] - 2026-01-20
### Changed
- SDK - Updated DotNet SDK to 10.0.102

## [0.0.219] - 2025-12-16
### Changed
- SDK - Updated DotNet SDK to 10.0.101

## [0.0.218] - 2025-11-29
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.200.1796
- Dependencies - Updated Credfeto.Enumeration to 1.2.133.1545
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.28.1637
- Dependencies - Updated Meziantou.Analyzer to 2.0.257
- Dependencies - Updated SonarAnalyzer.CSharp to 10.16.0.128591

## [0.0.217] - 2025-11-22
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.132.1532
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.117.912
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.27.1625
- Dependencies - Updated Meziantou.Analyzer to 2.0.254

## [0.0.216] - 2025-11-15
### Changed
- Dependencies - Updated FunFair.Test.Common to 6.2.5.1856
- Dependencies - Updated Serilog.Sinks.Console to 6.1.1
- Dependencies - Updated System.Reactive to 6.1.0
- Dependencies - Updated TwitchLib to 3.10.2

## [0.0.215] - 2025-11-15
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.131.1523
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.116.900
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.26.1607
- Dependencies - Updated Meziantou.Analyzer to 2.0.253
- Dependencies - Updated Credfeto.Date to 1.1.139.1389

## [0.0.214] - 2025-11-14
### Changed
- Dependencies - Updated Microsoft.Extensions to 10.0.0

## [0.0.213] - 2025-11-13
### Changed
- SDK - Updated DotNet SDK to 10.0.100
- Dependencies - Updated Meziantou.Analyzer to 2.0.252
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.9.1
- Dependencies - Updated Roslynator.Analyzers to 4.14.1
- Dependencies - Updated Credfeto.Date to 1.1.138.1330
- Dependencies - Updated Credfeto.Random to 1.0.140.1381
- Dependencies - Updated Credfeto.Services.Startup to 1.1.135.1309

## [0.0.212] - 2025-10-23
### Changed
- Dependencies - Updated xunit.analyzers to 1.24.0
- Dependencies - Updated xunit.v3 to 3.0.1
- Dotnet 10
- Dependencies - Updated Credfeto.Enumeration to 1.2.129.1430
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.115.836
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.25.1550

## [0.0.211] - 2025-08-17
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.114.790
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.22.1366
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.8.0
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.163.1249
- Dependencies - Updated Credfeto.Random to 1.0.137.1263
- Dependencies - Updated Credfeto.Services.Startup to 1.1.132.1191

## [0.0.210] - 2025-08-12
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.198.1632
- Dependencies - Updated Credfeto.Date to 1.1.137.1283

## [0.0.209] - 2025-08-12
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.162.1246
- Dependencies - Updated Credfeto.Random to 1.0.136.1257
- Dependencies - Updated Credfeto.Database to 1.2.197.1628
- Dependencies - Updated Credfeto.Services.Startup to 1.1.131.1185
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.113.784
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.21.1364
- Dependencies - Updated FunFair.Test.Common to 6.1.285.1620

## [0.0.208] - 2025-08-11
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.127.1366
- Dependencies - Updated Credfeto.Date to 1.1.136.1279

## [0.0.207] - 2025-08-11
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.126.1361
- Dependencies - Updated Credfeto.Database to 1.2.196.1621
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.161.1241
- Dependencies - Updated FunFair.Test.Common to 6.1.284.1617
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.112.779
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.20.1362

## [0.0.206] - 2025-08-10
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.160.1237
- Dependencies - Updated FunFair.Test.Common to 6.1.283.1612
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.19.1359

## [0.0.205] - 2025-08-10
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.135.1271
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.7.0
- Dependencies - Updated Credfeto.Database to 1.2.195.1616
- Dependencies - Updated Credfeto.Random to 1.0.135.1248
- Dependencies - Updated Credfeto.Services.Startup to 1.1.130.1176
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.111.775

## [0.0.204] - 2025-08-09
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.125.1355
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.18.1350
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.159.1233

## [0.0.203] - 2025-08-09
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.194.1609
- Dependencies - Updated Credfeto.Enumeration to 1.2.124.1351
- SDK - Updated DotNet SDK to 9.0.304
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.17.1347
- Dependencies - Updated FunFair.Test.Common to 6.1.282.1603

## [0.0.202] - 2025-08-08
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.134.1263
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.158.1225
- Dependencies - Updated Credfeto.Random to 1.0.134.1240
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.110.765
- Dependencies - Updated Credfeto.Services.Startup to 1.1.129.1166
- Dependencies - Updated Meziantou.Analyzer to 2.0.212

## [0.0.201] - 2025-08-08
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.193.1602
- Dependencies - Updated Credfeto.Enumeration to 1.2.123.1345
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.16.1341

## [0.0.200] - 2025-08-07
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.15.1339
- Dependencies - Updated Credfeto.Date to 1.1.133.1257
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.157.1220
- Dependencies - Updated FunFair.Test.Common to 6.1.281.1593
- Dependencies - Updated Credfeto.Database to 1.2.192.1598
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.109.760
- Dependencies - Updated Credfeto.Random to 1.0.133.1235
- Dependencies - Updated Credfeto.Services.Startup to 1.1.128.1161

## [0.0.199] - 2025-08-07
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.156.1217
- Dependencies - Updated Credfeto.Enumeration to 1.2.122.1340
- Dependencies - Updated Credfeto.Date to 1.1.132.1254
- Dependencies - Updated Credfeto.Database to 1.2.191.1595
- Dependencies - Updated Credfeto.Random to 1.0.132.1232
- Dependencies - Updated Meziantou.Analyzer to 2.0.211

## [0.0.198] - 2025-08-06
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.121.1337
- Dependencies - Updated Credfeto.Date to 1.1.131.1251
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.155.1214
- Dependencies - Updated Credfeto.Random to 1.0.131.1229
- Dependencies - Updated Credfeto.Services.Startup to 1.1.127.1157
- Dependencies - Updated Credfeto.Database to 1.2.190.1592
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.108.756
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.14.1336

## [0.0.197] - 2025-08-06
### Changed
- SDK - Updated DotNet SDK to 9.0.303
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.13.1330
- Dependencies - Updated Meziantou.Analyzer to 2.0.210
- Dependencies - Updated Philips.CodeAnalysis.DuplicateCodeAnalyzer to 1.6.4
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.6.4
- Dependencies - Updated Roslynator.Analyzers to 4.14.0
- Dependencies - Updated SonarAnalyzer.CSharp to 10.15.0.120848
- Dependencies - Updated xunit.analyzers to 1.23.0
- Dependencies - Updated xunit.v3 to 3.0.0
- Dependencies - Updated FunFair.Test.Common to 6.1.280.1580
- Dependencies - Updated Mediator to 3.0.1
- Dependencies - Updated Microsoft.Extensions to 9.0.8

## [0.0.196] - 2025-07-01
### Changed
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.6.2
- Dependencies - Updated Meziantou.Analyzer to 2.0.203
- Dependencies - Updated TwitchLib to 3.4.0

## [0.0.195] - 2025-06-23
### Changed
- Dependencies - Updated Credfeto.Random to 1.0.130.1154
- Dependencies - Updated Credfeto.Services.Startup to 1.1.126.1080
- Dependencies - Updated Credfeto.Database to 1.2.188.1512
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.107.685
- Dependencies - Updated FunFair.Test.Common to 6.1.274.1486

## [0.0.194] - 2025-06-23
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.6.1242
- Dependencies - Updated Credfeto.Date to 1.1.130.1175
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.154.1141

## [0.0.193] - 2025-06-22
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.187.1509
- Dependencies - Updated Credfeto.Enumeration to 1.2.119.1263

## [0.0.192] - 2025-06-22
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.5.1240
- Dependencies - Updated Credfeto.Date to 1.1.129.1171
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.153.1137
- Dependencies - Updated FunFair.Test.Common to 6.1.273.1481
- Dependencies - Updated Credfeto.Database to 1.2.186.1505
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.106.680
- Dependencies - Updated Credfeto.Random to 1.0.129.1149
- Dependencies - Updated Credfeto.Services.Startup to 1.1.125.1075

## [0.0.191] - 2025-06-22
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.118.1259
- Dependencies - Updated Credfeto.Database to 1.2.185.1503

## [0.0.190] - 2025-06-21
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.4.1237
- Dependencies - Updated Credfeto.Date to 1.1.128.1167
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.152.1133
- Dependencies - Updated FunFair.Test.Common to 6.1.272.1478
- Dependencies - Updated Credfeto.Database to 1.2.184.1499
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.105.676
- Dependencies - Updated Credfeto.Random to 1.0.128.1145
- Dependencies - Updated Credfeto.Services.Startup to 1.1.124.1071

## [0.0.189] - 2025-06-21
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.117.1255
- Dependencies - Updated Credfeto.Database to 1.2.183.1497

## [0.0.188] - 2025-06-21
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.127.1165
- Dependencies - Updated Credfeto.Random to 1.0.127.1143
- Dependencies - Updated Credfeto.Services.Startup to 1.1.123.1069

## [0.0.187] - 2025-06-20
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.3.1234
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.151.1127
- Dependencies - Updated FunFair.Test.Common to 6.1.271.1475

## [0.0.186] - 2025-06-20
### Changed
- Dependencies - Updated FunFair.Test.Common to 6.1.270.1471
- Dependencies - Updated Credfeto.Database to 1.2.181.1487
- Dependencies - Updated Credfeto.Enumeration to 1.2.116.1247

## [0.0.185] - 2025-06-19
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.2.1228
- Dependencies - Updated Credfeto.Date to 1.1.126.1154
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.150.1120
- Dependencies - Updated Credfeto.Database to 1.2.180.1482
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.103.663
- Dependencies - Updated Credfeto.Random to 1.0.126.1132
- Dependencies - Updated Credfeto.Services.Startup to 1.1.122.1059

## [0.0.184] - 2025-06-19
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.115.1242
- Dependencies - Updated Credfeto.Database to 1.2.179.1480

## [0.0.183] - 2025-06-18
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.102.657
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.1.1215
- Dependencies - Updated SonarAnalyzer.CSharp to 10.12.0.118525
- Dependencies - Updated Credfeto.Random to 1.0.125.1126
- Dependencies - Updated Credfeto.Services.Startup to 1.1.121.1053
- Dependencies - Updated FunFair.Test.Common to 6.1.269.1462

## [0.0.182] - 2025-06-17
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.125.1148
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.149.1114

## [0.0.181] - 2025-06-17
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.178.1473

## [0.0.180] - 2025-06-17
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.177.1470
- Dependencies - Updated System.Interactive.Async to 6.0.3
- Dependencies - Updated Credfeto.Enumeration to 1.2.114.1235

## [0.0.179] - 2025-06-16
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.148.1110
- Dependencies - Updated Credfeto.Date to 1.1.124.1144
- Dependencies - Updated Credfeto.Random to 1.0.124.1122
- Dependencies - Updated Credfeto.Services.Startup to 1.1.120.1049
- Dependencies - Updated Credfeto.Database to 1.2.176.1467
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.101.652
- Dependencies - Updated Meziantou.Analyzer to 2.0.202

## [0.0.178] - 2025-06-13
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.113.1231
- Dependencies - Updated Credfeto.Database to 1.2.175.1465

## [0.0.177] - 2025-06-13
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.112.1229
- Dependencies - Updated Credfeto.Services.Startup to 1.1.119.1047
- Dependencies - Updated Credfeto.Database to 1.2.174.1463
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.100.650
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.147.1108
- Dependencies - Updated Credfeto.Date to 1.1.123.1142
- Dependencies - Updated Credfeto.Random to 1.0.123.1120

## [0.0.176] - 2025-06-12
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.145.1104
- Dependencies - Updated Credfeto.Date to 1.1.121.1138
- Dependencies - Updated Credfeto.Random to 1.0.121.1116
- Dependencies - Updated Credfeto.Services.Startup to 1.1.118.1044
- Dependencies - Updated Credfeto.Database to 1.2.173.1459
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.99.647
- SDK - Updated DotNet SDK to 9.0.301

## [0.0.175] - 2025-06-12
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.111.1223
- Dependencies - Updated Credfeto.Database to 1.2.172.1454

## [0.0.174] - 2025-06-11
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.144.1099
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.98.642

## [0.0.173] - 2025-06-11
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.110.1215
- Dependencies - Updated Microsoft.Extensions to 9.0.6
- Dependencies - Updated Credfeto.Database to 1.2.171.1446
- Dependencies - Updated Credfeto.Date to 1.1.120.1127
- Dependencies - Updated Credfeto.Random to 1.0.120.1105
- Dependencies - Updated Credfeto.Services.Startup to 1.1.117.1033

## [0.0.172] - 2025-06-10
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.143.1091
- Dependencies - Updated Credfeto.Date to 1.1.119.1124
- Dependencies - Updated Credfeto.Database to 1.2.170.1440
- Dependencies - Updated Credfeto.Random to 1.0.119.1102
- Dependencies - Updated Credfeto.Services.Startup to 1.1.116.1029
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.97.634

## [0.0.171] - 2025-06-10
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.109.1213
- Dependencies - Updated Credfeto.Database to 1.2.169.1438

## [0.0.170] - 2025-06-09
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.142.1089
- Dependencies - Updated Credfeto.Date to 1.1.118.1122
- Dependencies - Updated Credfeto.Random to 1.0.118.1100
- Dependencies - Updated Credfeto.Database to 1.2.168.1436
- Dependencies - Updated Credfeto.Services.Startup to 1.1.115.1027
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.96.632

## [0.0.169] - 2025-06-09
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.108.1210
- Dependencies - Updated Credfeto.Database to 1.2.167.1434

## [0.0.168] - 2025-06-09
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.117.1120
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.141.1087
- Dependencies - Updated Credfeto.Random to 1.0.117.1098
- Dependencies - Updated Credfeto.Services.Startup to 1.1.114.1025
- Dependencies - Updated Credfeto.Database to 1.2.166.1432
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.95.630

## [0.0.167] - 2025-06-08
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.107.1208
- Dependencies - Updated Credfeto.Database to 1.2.165.1430

## [0.0.166] - 2025-06-08
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.140.1085
- Dependencies - Updated Credfeto.Date to 1.1.116.1118
- Dependencies - Updated Credfeto.Random to 1.0.116.1096
- Dependencies - Updated Credfeto.Services.Startup to 1.1.113.1023
- Dependencies - Updated Credfeto.Database to 1.2.164.1428
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.94.628

## [0.0.165] - 2025-06-07
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.106.1206
- Dependencies - Updated Credfeto.Database to 1.2.163.1426

## [0.0.164] - 2025-06-07
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.139.1081
- Dependencies - Updated Credfeto.Date to 1.1.115.1114
- Dependencies - Updated Credfeto.Random to 1.0.115.1092
- Dependencies - Updated Credfeto.Services.Startup to 1.1.112.1019
- Dependencies - Updated Credfeto.Database to 1.2.162.1422
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.93.624
- Dependencies - Updated xunit.analyzers to 1.22.0
- Dependencies - Updated xunit.v3 to 2.0.3

## [0.0.163] - 2025-06-07
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 10.11.0.117924
- Dependencies - Updated Credfeto.Enumeration to 1.2.105.1202
- Dependencies - Updated Credfeto.Database to 1.2.161.1420

## [0.0.162] - 2025-06-05
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.138.1074
- Dependencies - Updated Credfeto.Date to 1.1.114.1107
- Dependencies - Updated Credfeto.Random to 1.0.114.1085
- Dependencies - Updated Credfeto.Services.Startup to 1.1.111.1012
- Dependencies - Updated Credfeto.Database to 1.2.160.1413
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.92.617

## [0.0.161] - 2025-06-05
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.104.1195
- Dependencies - Updated Credfeto.Database to 1.2.159.1411

## [0.0.160] - 2025-06-05
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.137.1072
- Dependencies - Updated Credfeto.Date to 1.1.113.1105
- Dependencies - Updated Credfeto.Random to 1.0.113.1083
- Dependencies - Updated Credfeto.Services.Startup to 1.1.110.1010
- Dependencies - Updated Credfeto.Database to 1.2.158.1409
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.91.615

## [0.0.159] - 2025-06-04
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.157.1407
- Dependencies - Updated Credfeto.Enumeration to 1.2.103.1193

## [0.0.158] - 2025-06-04
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.136.1069
- Dependencies - Updated Credfeto.Date to 1.1.112.1102
- Dependencies - Updated Credfeto.Random to 1.0.112.1080
- Dependencies - Updated Credfeto.Services.Startup to 1.1.109.1007
- Dependencies - Updated Credfeto.Database to 1.2.156.1404
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.90.612

## [0.0.157] - 2025-06-03
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.102.1190
- Dependencies - Updated Credfeto.Database to 1.2.155.1402
- Dependencies - Updated FluentValidation to 11.3.1

## [0.0.156] - 2025-06-03
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.135.1066
- Dependencies - Updated Credfeto.Date to 1.1.111.1100
- Dependencies - Updated Credfeto.Random to 1.0.111.1078
- Dependencies - Updated Credfeto.Services.Startup to 1.1.108.1005
- Dependencies - Updated Credfeto.Database to 1.2.154.1400
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.89.610

## [0.0.155] - 2025-06-02
### Changed
- Dependencies - Updated Serilog.Extensions.Logging to 9.0.2
- Dependencies - Updated Credfeto.Enumeration to 1.2.101.1187
- Dependencies - Updated Credfeto.Database to 1.2.153.1397

## [0.0.154] - 2025-06-01
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.134.1059
- Dependencies - Updated Credfeto.Date to 1.1.110.1093
- Dependencies - Updated Credfeto.Random to 1.0.110.1071
- Dependencies - Updated Credfeto.Services.Startup to 1.1.107.998
- Dependencies - Updated Credfeto.Database to 1.2.152.1391
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.88.603

## [0.0.153] - 2025-06-01
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.151.1389
- Dependencies - Updated Credfeto.Enumeration to 1.2.100.1181

## [0.0.152] - 2025-06-01
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.133.1057
- Dependencies - Updated Credfeto.Date to 1.1.109.1091
- Dependencies - Updated Credfeto.Random to 1.0.109.1069
- Dependencies - Updated Credfeto.Services.Startup to 1.1.106.996
- Dependencies - Updated Credfeto.Database to 1.2.150.1387
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.87.601

## [0.0.151] - 2025-05-31
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.149.1385
- Dependencies - Updated Credfeto.Enumeration to 1.2.99.1179

## [0.0.150] - 2025-05-31
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.108.1089
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.132.1055
- Dependencies - Updated Credfeto.Random to 1.0.108.1067
- Dependencies - Updated Credfeto.Services.Startup to 1.1.105.994
- Dependencies - Updated Credfeto.Database to 1.2.148.1383
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.86.599

## [0.0.149] - 2025-05-31
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.98.1177
- Dependencies - Updated Credfeto.Database to 1.2.147.1381

## [0.0.148] - 2025-05-30
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.107.1087
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.131.1054
- Dependencies - Updated Credfeto.Random to 1.0.107.1065
- Dependencies - Updated Credfeto.Services.Startup to 1.1.104.992
- Dependencies - Updated Credfeto.Database to 1.2.146.1379
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.85.597

## [0.0.147] - 2025-05-29
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.97.1173
- Dependencies - Updated Credfeto.Database to 1.2.145.1375

## [0.0.146] - 2025-05-29
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.130.1050
- Dependencies - Updated Credfeto.Date to 1.1.106.1083
- Dependencies - Updated Credfeto.Random to 1.0.106.1061
- Dependencies - Updated Credfeto.Services.Startup to 1.1.103.988
- Dependencies - Updated Credfeto.Database to 1.2.144.1373
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.84.593

## [0.0.145] - 2025-05-29
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.96.1171
- Dependencies - Updated Credfeto.Database to 1.2.143.1371

## [0.0.144] - 2025-05-28
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.105.1081
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.129.1048
- Dependencies - Updated Credfeto.Random to 1.0.105.1059
- Dependencies - Updated Credfeto.Database to 1.2.142.1369
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.83.591
- Dependencies - Updated Credfeto.Services.Startup to 1.1.102.986

## [0.0.143] - 2025-05-28
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.95.1168
- Dependencies - Updated Credfeto.Database to 1.2.141.1366

## [0.0.142] - 2025-05-27
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.128.1045
- Dependencies - Updated Credfeto.Date to 1.1.104.1078
- Dependencies - Updated Credfeto.Random to 1.0.104.1056
- Dependencies - Updated Credfeto.Services.Startup to 1.1.101.983
- Dependencies - Updated Credfeto.Database to 1.2.140.1364
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.82.588

## [0.0.141] - 2025-05-27
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.139.1361
- Dependencies - Updated Credfeto.Enumeration to 1.2.94.1165

## [0.0.140] - 2025-05-26
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.127.1042
- Dependencies - Updated Credfeto.Date to 1.1.103.1075
- Dependencies - Updated Credfeto.Random to 1.0.103.1053
- Dependencies - Updated Credfeto.Services.Startup to 1.1.100.980
- Dependencies - Updated Credfeto.Database to 1.2.138.1359
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.81.585

## [0.0.139] - 2025-05-26
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.93.1163
- Dependencies - Updated Credfeto.Database to 1.2.137.1357

## [0.0.138] - 2025-05-25
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.102.1073
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.126.1040
- Dependencies - Updated Credfeto.Random to 1.0.102.1051
- Dependencies - Updated Credfeto.Services.Startup to 1.1.99.978
- Dependencies - Updated Credfeto.Database to 1.2.136.1355
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.80.583

## [0.0.137] - 2025-05-25
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.92.1161
- Dependencies - Updated Credfeto.Database to 1.2.135.1353

## [0.0.136] - 2025-05-25
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.101.1071
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.125.1038
- Dependencies - Updated Credfeto.Random to 1.0.101.1049
- Dependencies - Updated Credfeto.Services.Startup to 1.1.98.976
- Dependencies - Updated Credfeto.Database to 1.2.134.1351
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.79.581

## [0.0.135] - 2025-05-24
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.91.1159
- Dependencies - Updated Credfeto.Database to 1.2.133.1349

## [0.0.134] - 2025-05-24
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.124.1036
- Dependencies - Updated Credfeto.Date to 1.1.100.1069
- Dependencies - Updated Credfeto.Random to 1.0.100.1047
- Dependencies - Updated Credfeto.Services.Startup to 1.1.97.974
- Dependencies - Updated Credfeto.Database to 1.2.132.1347
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.78.579

## [0.0.133] - 2025-05-23
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.90.1157
- Dependencies - Updated Credfeto.Database to 1.2.131.1345

## [0.0.132] - 2025-05-23
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.99.1067
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.123.1034
- Dependencies - Updated Credfeto.Random to 1.0.99.1045
- Dependencies - Updated Credfeto.Services.Startup to 1.1.96.972
- Dependencies - Updated Credfeto.Database to 1.2.130.1343
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.77.577

## [0.0.131] - 2025-05-22
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.89.1151
- Dependencies - Updated Credfeto.Database to 1.2.129.1339

## [0.0.130] - 2025-05-22
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.122.1028
- Dependencies - Updated Credfeto.Date to 1.1.98.1063
- Dependencies - Updated Credfeto.Random to 1.0.98.1039
- Dependencies - Updated Credfeto.Database to 1.2.128.1337
- Dependencies - Updated Credfeto.Services.Startup to 1.1.95.968
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.76.571

## [0.0.129] - 2025-05-21
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.88.1149
- Dependencies - Updated Credfeto.Database to 1.2.127.1335

## [0.0.128] - 2025-05-21
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.126.1328
- Dependencies - Updated Credfeto.Random to 1.0.97.1032
- Dependencies - Updated Credfeto.Services.Startup to 1.1.94.961
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.75.564

## [0.0.127] - 2025-05-20
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 10.10.0.116381
- Dependencies - Updated Credfeto.Date to 1.1.97.1054
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.121.1021

## [0.0.126] - 2025-05-19
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.87.1134
- Dependencies - Updated Credfeto.Database to 1.2.125.1318

## [0.0.125] - 2025-05-18
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.120.1014
- Dependencies - Updated Credfeto.Date to 1.1.95.1046
- Dependencies - Updated Credfeto.Random to 1.0.96.1025
- Dependencies - Updated Credfeto.Services.Startup to 1.1.93.954
- Dependencies - Updated Credfeto.Database to 1.2.124.1316
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.74.557

## [0.0.124] - 2025-05-18
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.123.1314
- Dependencies - Updated Credfeto.Enumeration to 1.2.86.1132

## [0.0.123] - 2025-05-18
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.119.1012
- Dependencies - Updated Credfeto.Date to 1.1.94.1044
- Dependencies - Updated Credfeto.Random to 1.0.95.1023
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.73.555
- Dependencies - Updated Credfeto.Services.Startup to 1.1.92.952

## [0.0.122] - 2025-05-17
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.85.1130
- Dependencies - Updated Credfeto.Database to 1.2.122.1310

## [0.0.121] - 2025-05-17
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.93.1042
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.118.1010
- Dependencies - Updated Credfeto.Random to 1.0.94.1021
- Dependencies - Updated Credfeto.Database to 1.2.121.1308
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.72.553
- Dependencies - Updated Credfeto.Services.Startup to 1.1.91.950

## [0.0.120] - 2025-05-16
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.84.1127
- Dependencies - Updated Credfeto.Database to 1.2.120.1305

## [0.0.119] - 2025-05-16
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.119.1303
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.71.550

## [0.0.118] - 2025-05-16
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.117.1007
- Dependencies - Updated Credfeto.Date to 1.1.92.1039
- Dependencies - Updated Credfeto.Random to 1.0.93.1018
- Dependencies - Updated Credfeto.Services.Startup to 1.1.90.947

## [0.0.117] - 2025-05-15
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.118.1299
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.116.1005
- Dependencies - Updated Credfeto.Enumeration to 1.2.83.1123
- Dependencies - Updated Credfeto.Date to 1.1.91.1037

## [0.0.116] - 2025-05-15
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.70.545
- Dependencies - Updated Credfeto.Random to 1.0.92.1015
- Dependencies - Updated Credfeto.Services.Startup to 1.1.89.944
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.115.1003

## [0.0.115] - 2025-05-14
### Changed
- SDK - Updated DotNet SDK to 9.0.300
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.14.15
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.114.1001
- Dependencies - Updated Credfeto.Enumeration to 1.2.82.1120
- Dependencies - Updated Credfeto.Database to 1.2.117.1295
- Dependencies - Updated Credfeto.Date to 1.1.90.1034

## [0.0.114] - 2025-05-14
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.0.1124
- Dependencies - Updated Microsoft.Extensions to 9.0.5
- Dependencies - Updated Credfeto.Date to 1.1.89.1028
- Dependencies - Updated Credfeto.Random to 1.0.91.1008

## [0.0.113] - 2025-05-06
### Changed
- Dependencies - Updated Nullable.Extended.Analyzer to 1.15.6581
- Dependencies - Updated SonarAnalyzer.CSharp to 10.9.0.115408
- Dependencies - Updated Meziantou.Analyzer to 2.0.201
- Dependencies - Updated xunit.v3 to 2.0.2
- Dependencies - Updated Credfeto.Database to 1.2.116.1277

## [0.0.112] - 2025-04-28
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.114.1259
- Dependencies - Updated Credfeto.Enumeration to 1.2.81.1087

## [0.0.111] - 2025-04-28
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.87.1001
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.112.972
- Dependencies - Updated Credfeto.Random to 1.0.89.982
- Dependencies - Updated Credfeto.Database to 1.2.113.1257
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.68.513
- Dependencies - Updated Credfeto.Services.Startup to 1.1.87.910

## [0.0.110] - 2025-04-27
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.199
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.67.507
- Dependencies - Updated Credfeto.Random to 1.0.88.979
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.111.969
- Dependencies - Updated Credfeto.Date to 1.1.86.998
- Dependencies - Updated Credfeto.Services.Startup to 1.1.86.907
- Dependencies - Updated Credfeto.Database to 1.2.112.1254
- Dependencies - Updated Credfeto.Enumeration to 1.2.80.1084

## [0.0.109] - 2025-04-25
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.79.1071
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.66.501

## [0.0.108] - 2025-04-25
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.78.1065
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.65.495
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.110.955
- Dependencies - Updated Credfeto.Date to 1.1.85.987
- Dependencies - Updated Credfeto.Random to 1.0.87.969
- Dependencies - Updated Credfeto.Services.Startup to 1.1.85.895
- Dependencies - Updated Credfeto.Database to 1.2.110.1228
- Dependencies - Updated Meziantou.Analyzer to 2.0.198

## [0.0.107] - 2025-04-24
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.77.1054
- Dependencies - Updated Credfeto.Database to 1.2.108.1213
- Dependencies - Updated Credfeto.Date to 1.1.84.982
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.109.950
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.64.491
- Dependencies - Updated CSharpier.MSBuild to 1.0.0
- Dependencies - Updated Credfeto.Random to 1.0.86.964
- Dependencies - Updated Credfeto.Services.Startup to 1.1.84.890

## [0.0.106] - 2025-04-21
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.76.1049
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.62.480
- Dependencies - Updated Credfeto.Date to 1.1.82.971
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.107.939
- Dependencies - Updated Credfeto.Random to 1.0.84.953
- Dependencies - Updated Credfeto.Services.Startup to 1.1.82.879

## [0.0.105] - 2025-04-20
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.106.1202
- Dependencies - Updated Credfeto.Enumeration to 1.2.75.1045
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.61.476
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.79.1041
- Dependencies - Updated Credfeto.Date to 1.1.81.967
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.106.935
- Dependencies - Updated Credfeto.Random to 1.0.83.950
- Dependencies - Updated Credfeto.Services.Startup to 1.1.81.875
- Dependencies - Updated FunFair.Test.Common to 6.1.268.1269
- Dependencies - Updated Meziantou.Analyzer to 2.0.197

## [0.0.104] - 2025-04-16
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.78.1039
- Dependencies - Updated Credfeto.Enumeration to 1.2.74.1041
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.60.472
- Dependencies - Updated Credfeto.Date to 1.1.80.963
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.105.931
- Dependencies - Updated Credfeto.Services.Startup to 1.1.80.872

## [0.0.103] - 2025-04-14
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.105.1194
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.77.1037
- Dependencies - Updated Credfeto.Enumeration to 1.2.73.1040

## [0.0.102] - 2025-04-12
### Changed
- Dependencies - Updated Credfeto.Services.Startup to 1.1.79.867
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.104.927
- Dependencies - Updated FunFair.Test.Common to 6.1.267.1259
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.59.468
- Dependencies - Updated Credfeto.Random to 1.0.82.943

## [0.0.101] - 2025-04-12
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.72.1035
- Dependencies - Updated Credfeto.Date to 1.1.78.956
- Dependencies - Updated Credfeto.Random to 1.0.81.940
- Dependencies - Updated Meziantou.Analyzer to 2.0.196

## [0.0.100] - 2025-04-10
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.76.1027
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.103.918
- Dependencies - Updated FunFair.Test.Common to 6.1.266.1250
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.58.459

## [0.0.99] - 2025-04-09
### Changed
- Dependencies - Updated xunit.analyzers to 1.21.0
- Dependencies - Updated xunit.v3 to 2.0.1
- Dependencies - Updated SonarAnalyzer.CSharp to 10.8.0.113526
- Dependencies - Updated Microsoft.Extensions to 9.0.4
- SDK - Updated DotNet SDK to 9.0.203
- Dependencies - Updated Meziantou.Analyzer to 2.0.195

## [0.0.98] - 2025-03-25
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.57.416
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.74.984
- Dependencies - Updated Credfeto.Date to 1.1.77.912
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.102.878
- Dependencies - Updated Credfeto.Random to 1.0.80.895
- Dependencies - Updated Credfeto.Services.Startup to 1.1.78.820
- Dependencies - Updated FunFair.Test.Common to 6.1.265.1215
- Dependencies - Updated Serilog.Extensions.Logging to 9.0.1

## [0.0.97] - 2025-03-24
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.101.872
- Dependencies - Updated Credfeto.Date to 1.1.76.906
- Dependencies - Updated Credfeto.Random to 1.0.79.889
- Dependencies - Updated Credfeto.Database to 1.2.104.1140
- Dependencies - Updated Credfeto.Services.Startup to 1.1.77.814

## [0.0.96] - 2025-03-22
### Changed
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.13.61
- Dependencies - Updated Microsoft.Extensions to 9.0.3
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.100.855
- Dependencies - Updated Credfeto.Random to 1.0.78.870
- Dependencies - Updated Credfeto.Database to 1.2.103.1129
- Dependencies - Updated Credfeto.Enumeration to 1.2.70.976
- Dependencies - Updated Meziantou.Analyzer to 2.0.189
- SDK - Updated DotNet SDK to 9.0.202
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.73.978
- Dependencies - Updated FunFair.Test.Common to 6.1.264.1201

## [0.0.95] - 2025-03-06
### Changed
- Dependencies - Updated FunFair.Test.Common to 6.1.262.1177
- Dependencies - Updated Credfeto.Database to 1.2.100.1106
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.56.380
- Dependencies - Updated Credfeto.Date to 1.1.75.877
- Dependencies - Updated Credfeto.Random to 1.0.77.859

## [0.0.94] - 2025-03-05
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 10.7.0.110445
- Dependencies - Updated FunFair.Test.Common to 6.1.261.1171
- Dependencies - Updated Credfeto.Enumeration to 1.2.67.955

## [0.0.93] - 2025-02-26
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.99.826
- Dependencies - Updated Meziantou.Analyzer to 2.0.188
- Dependencies - Updated Roslynator.Analyzers to 4.13.1
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.55.367
- Dependencies - Updated FunFair.Test.Common to 6.1.260.1166
- Dependencies - Updated Credfeto.Database to 1.2.99.1099

## [0.0.92] - 2025-02-15
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.98.801
- Dependencies - Updated xunit.analyzers to 1.20.0
- Dependencies - Updated xunit.runner.visualstudio to 3.0.2
- SDK - Updated DotNet SDK to 9.0.200
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.54.350
- Dependencies - Updated Meziantou.Analyzer to 2.0.187
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.13.2
- Dependencies - Updated Roslynator.Analyzers to 4.13.0
- Dependencies - Updated Microsoft.Extensions to 9.0.2
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.13.0
- Dependencies - Updated Credfeto.Date to 1.1.74.856
- Dependencies - Updated Credfeto.Random to 1.0.76.837
- Dependencies - Updated Credfeto.Services.Startup to 1.1.76.763
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.68.928
- Dependencies - Updated FunFair.Test.Common to 6.1.258.1152
- Dependencies - Updated Credfeto.Database to 1.2.98.1081

## [0.0.89] - 2025-02-04
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.97.1052
- Dependencies - Updated Credfeto.Enumeration to 1.2.66.909

## [0.0.88] - 2025-02-03
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.97.795
- Dependencies - Updated Credfeto.Date to 1.1.72.832
- Dependencies - Updated Credfeto.Random to 1.0.74.810
- Dependencies - Updated Credfeto.Database to 1.2.96.1050
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.52.332
- Dependencies - Updated Credfeto.Services.Startup to 1.1.73.739

## [0.0.87] - 2025-02-03
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.95.1043
- Dependencies - Updated Credfeto.Enumeration to 1.2.65.902
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.66.900
- Dependencies - Updated FunFair.Test.Common to 6.1.255.1124

## [0.0.86] - 2025-02-01
### Changed
- Dependencies - Updated Roslynator.Analyzers to 4.12.11
- Dependencies - Updated SonarAnalyzer.CSharp to 10.6.0.109712
- Dependencies - Updated FunFair.Test.Common to 6.1.254.1118
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.65.898
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.51.325

## [0.0.85] - 2025-01-28
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.71.814
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.96.777
- Dependencies - Updated Credfeto.Random to 1.0.73.792
- Dependencies - Updated Credfeto.Services.Startup to 1.1.72.721
- Dependencies - Updated Credfeto.Database to 1.2.94.1030

## [0.0.84] - 2025-01-28
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.93.1028
- Dependencies - Updated Credfeto.Enumeration to 1.2.64.889
- Dependencies - Updated Credfeto.Date to 1.1.70.812
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.95.775
- Dependencies - Updated Credfeto.Random to 1.0.72.790
- Dependencies - Updated Credfeto.Services.Startup to 1.1.71.719

## [0.0.83] - 2025-01-27
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.92.1025
- Dependencies - Updated Credfeto.Enumeration to 1.2.63.887
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.50.312
- Dependencies - Updated Credfeto.Date to 1.1.69.810
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.94.773
- Dependencies - Updated Credfeto.Random to 1.0.71.788
- Dependencies - Updated Credfeto.Services.Startup to 1.1.70.717

## [0.0.82] - 2025-01-26
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.91.1020
- Dependencies - Updated Credfeto.Enumeration to 1.2.62.883
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.64.879
- Dependencies - Updated Credfeto.Date to 1.1.68.806
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.93.769
- Dependencies - Updated Credfeto.Random to 1.0.70.785
- Dependencies - Updated Credfeto.Services.Startup to 1.1.69.713
- Dependencies - Updated FunFair.Test.Common to 6.1.253.1102
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.49.309

## [0.0.81] - 2025-01-26
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.61.881
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.48.307
- Dependencies - Updated Credfeto.Date to 1.1.67.804
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.92.767
- Dependencies - Updated Credfeto.Random to 1.0.69.783
- Dependencies - Updated Credfeto.Services.Startup to 1.1.68.711

## [0.0.80] - 2025-01-25
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.90.1017

## [0.0.79] - 2025-01-25
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.60.877
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.47.303
- Dependencies - Updated Credfeto.Date to 1.1.66.800
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.91.763
- Dependencies - Updated Credfeto.Random to 1.0.68.779
- Dependencies - Updated Credfeto.Services.Startup to 1.1.67.707
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.63.876
- Dependencies - Updated FunFair.Test.Common to 6.1.252.1099

## [0.0.78] - 2025-01-24
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.89.1009
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.62.873
- Dependencies - Updated FunFair.Test.Common to 6.1.251.1096

## [0.0.77] - 2025-01-24
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.90.758
- Dependencies - Updated Credfeto.Enumeration to 1.2.59.872
- Dependencies - Updated Credfeto.Date to 1.1.65.795
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.46.298
- Dependencies - Updated Credfeto.Random to 1.0.67.774
- Dependencies - Updated Credfeto.Services.Startup to 1.1.66.702

## [0.0.76] - 2025-01-23
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.88.1002
- Dependencies - Updated FunFair.Test.Common to 6.1.250.1092
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.61.870

## [0.0.75] - 2025-01-23
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.58.866
- Dependencies - Updated Credfeto.Date to 1.1.64.789
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.89.752
- Dependencies - Updated Credfeto.Random to 1.0.66.768
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.45.292
- Dependencies - Updated Credfeto.Services.Startup to 1.1.65.696

## [0.0.74] - 2025-01-23
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.87.994
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.59.864
- Dependencies - Updated FunFair.Test.Common to 6.1.249.1087

## [0.0.73] - 2025-01-22
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.57.857
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.44.283
- Dependencies - Updated Credfeto.Date to 1.1.63.780
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.88.744
- Dependencies - Updated Credfeto.Random to 1.0.65.759
- Dependencies - Updated Credfeto.Services.Startup to 1.1.64.687
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.58.861
- Dependencies - Updated FunFair.Test.Common to 6.1.248.1085

## [0.0.72] - 2025-01-21
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.86.988

## [0.0.71] - 2025-01-20
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.85.985
- Dependencies - Updated Credfeto.Enumeration to 1.2.55.854
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.43.281
- Dependencies - Updated Credfeto.Date to 1.1.62.778
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.87.742
- Dependencies - Updated Credfeto.Services.Startup to 1.1.63.685

## [0.0.70] - 2025-01-20
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.54.847
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.86.736
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.57.858
- Dependencies - Updated FunFair.Test.Common to 6.1.247.1082
- Dependencies - Updated Credfeto.Database to 1.2.84.980
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.42.276

## [0.0.68] - 2025-01-18
### Changed
- SDK - Updated DotNet SDK to 9.0.102
- Dependencies - Updated FunFair.Test.Common to 6.1.245.1069
- Dependencies - Updated Microsoft.Extensions to 9.0.1
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.56.855

## [0.0.67] - 2025-01-14
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.53.824
- Dependencies - Updated xunit.analyzers to 1.19.0
- Dependencies - Updated xunit.runner.visualstudio to 3.0.1
- Dependencies - Updated Meziantou.Analyzer to 2.0.186
- Dependencies - Updated SonarAnalyzer.CSharp to 10.5.0.109200
- Dependencies - Updated Credfeto.Database to 1.2.82.957
- Dependencies - Updated Credfeto.Date to 1.1.61.756

## [0.0.66] - 2025-01-09
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.60.748
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.85.713
- Dependencies - Updated Credfeto.Random to 1.0.63.727
- Dependencies - Updated Credfeto.Database to 1.2.80.946
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.41.250
- Dependencies - Updated Credfeto.Services.Startup to 1.1.62.654

## [0.0.65] - 2025-01-08
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.79.942
- Dependencies - Updated Credfeto.Enumeration to 1.2.52.820
- Dependencies - Updated Meziantou.Analyzer to 2.0.185
- Dependencies - Updated xunit to 2.9.3

## [0.0.64] - 2025-01-08
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.84.709
- Dependencies - Updated Credfeto.Date to 1.1.59.744
- Dependencies - Updated Credfeto.Random to 1.0.62.723
- Dependencies - Updated Credfeto.Database to 1.2.78.940
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.40.246
- Dependencies - Updated Credfeto.Services.Startup to 1.1.61.650

## [0.0.63] - 2025-01-07
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.77.938
- Dependencies - Updated Credfeto.Enumeration to 1.2.51.818

## [0.0.62] - 2025-01-07
### Changed
- Dependencies - Updated Credfeto.Random to 1.0.61.721
- Dependencies - Updated Credfeto.Database to 1.2.76.936
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.39.244
- Dependencies - Updated Credfeto.Services.Startup to 1.1.60.648

## [0.0.61] - 2025-01-07
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.83.704
- Dependencies - Updated Credfeto.Date to 1.1.58.740
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.53.833

## [0.0.60] - 2025-01-06
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.75.931
- Dependencies - Updated Credfeto.Enumeration to 1.2.50.814

## [0.0.59] - 2025-01-05
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.57.737
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.82.701
- Dependencies - Updated Credfeto.Database to 1.2.74.929
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.38.239
- Dependencies - Updated Credfeto.Random to 1.0.60.716
- Dependencies - Updated Credfeto.Services.Startup to 1.1.59.643

## [0.0.58] - 2025-01-05
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.73.927
- Dependencies - Updated Credfeto.Enumeration to 1.2.49.812

## [0.0.57] - 2025-01-04
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.56.735
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.81.699
- Dependencies - Updated Credfeto.Database to 1.2.72.925
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.37.237
- Dependencies - Updated Credfeto.Random to 1.0.59.714
- Dependencies - Updated Credfeto.Services.Startup to 1.1.58.641

## [0.0.56] - 2025-01-04
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.48.810
- Dependencies - Updated Credfeto.Database to 1.2.71.923

## [0.0.55] - 2025-01-04
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.80.697
- Dependencies - Updated Credfeto.Date to 1.1.55.733
- Dependencies - Updated Credfeto.Random to 1.0.58.712
- Dependencies - Updated Credfeto.Database to 1.2.70.921
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.36.235
- Dependencies - Updated Credfeto.Services.Startup to 1.1.57.639

## [0.0.54] - 2025-01-03
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.69.917
- Dependencies - Updated Credfeto.Enumeration to 1.2.47.806

## [0.0.53] - 2025-01-03
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.54.729
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.79.693
- Dependencies - Updated Credfeto.Database to 1.2.68.915
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.35.231
- Dependencies - Updated Credfeto.Random to 1.0.57.709
- Dependencies - Updated Credfeto.Services.Startup to 1.1.56.635

## [0.0.52] - 2025-01-03
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.46.804
- Dependencies - Updated Credfeto.Database to 1.2.67.913

## [0.0.51] - 2025-01-02
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.78.689
- Dependencies - Updated Credfeto.Date to 1.1.53.725
- Dependencies - Updated Credfeto.Random to 1.0.56.705
- Dependencies - Updated Credfeto.Database to 1.2.66.909
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.34.227
- Dependencies - Updated Credfeto.Services.Startup to 1.1.55.631
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.52.823
- Dependencies - Updated FunFair.Test.Common to 6.1.242.1044

## [0.0.50] - 2025-01-02
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.65.907
- Dependencies - Updated Credfeto.Enumeration to 1.2.45.800

## [0.0.49] - 2025-01-01
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.52.723
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.77.687
- Dependencies - Updated Credfeto.Random to 1.0.55.703
- Dependencies - Updated Credfeto.Database to 1.2.63.904
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.33.225
- Dependencies - Updated Credfeto.Services.Startup to 1.1.54.629

## [0.0.48] - 2025-01-01
### Changed
- Dependencies - Updated Nullable.Extended.Analyzer to 1.15.6495
- Dependencies - Updated Meziantou.Analyzer to 2.0.184
- Dependencies - Updated Credfeto.Enumeration to 1.2.44.798
- Dependencies - Updated Credfeto.Date to 1.1.51.721
- Dependencies - Updated Credfeto.Random to 1.0.54.701
- Dependencies - Updated Credfeto.Services.Startup to 1.1.53.627

## [0.0.47] - 2024-12-18
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.62.892

## [0.0.46] - 2024-12-18
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.43.772
- Dependencies - Updated xunit.analyzers to 1.18.0
- Dependencies - Updated xunit.runner.visualstudio to 3.0.0
- Dependencies - Updated Credfeto.Database to 1.2.61.881
- Dependencies - Updated Roslynator.Analyzers to 4.12.10
- Dependencies - Updated Credfeto.Random to 1.0.53.682
- Dependencies - Updated Credfeto.Services.Startup to 1.1.52.608
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.32.207
- Dependencies - Updated FunFair.Test.Common to 6.1.241.1032
- Dependencies - Updated SonarAnalyzer.CSharp to 10.4.0.108396

## [0.0.45] - 2024-12-16
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.50.696
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.76.662
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.31.198

## [0.0.44] - 2024-12-16
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.42.770

## [0.0.43] - 2024-12-15
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.49.692
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.75.658
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.30.194

## [0.0.42] - 2024-12-15
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.74.656
- Dependencies - Updated Credfeto.Enumeration to 1.2.41.765
- Dependencies - Updated Credfeto.Date to 1.1.48.690
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.29.192

## [0.0.41] - 2024-12-15
### Changed
- SDK - Updated DotNet SDK to 9.0.101
- Dependencies - Updated Serilog.Extensions.Logging to 9.0.0

## [0.0.40] - 2024-12-04
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.47.675
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.73.642
- Dependencies - Updated Credfeto.Database to 1.2.60.853
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.28.176
- Dependencies - Updated Credfeto.Random to 1.0.52.662
- Dependencies - Updated Credfeto.Services.Startup to 1.1.51.589

## [0.0.39] - 2024-12-03
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.40.746
- Dependencies - Updated Credfeto.Database to 1.2.59.851

## [0.0.38] - 2024-12-03
### Changed
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.72.640
- Dependencies - Updated Credfeto.Date to 1.1.46.673
- Dependencies - Updated Credfeto.Services.Startup to 1.1.50.587
- Dependencies - Updated Credfeto.Database to 1.2.58.849
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.27.174
- Dependencies - Updated Credfeto.Random to 1.0.51.660

## [0.0.37] - 2024-12-03
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.57.847
- Dependencies - Updated Credfeto.Enumeration to 1.2.39.744

## [0.0.36] - 2024-12-02
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.45.671
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.71.638
- Dependencies - Updated Credfeto.Database to 1.2.56.845
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.26.172
- Dependencies - Updated Credfeto.Random to 1.0.49.657
- Dependencies - Updated Credfeto.Services.Startup to 1.1.49.585

## [0.0.35] - 2024-12-02
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.38.742
- Dependencies - Updated Credfeto.Database to 1.2.55.843

## [0.0.34] - 2024-12-01
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.44.669
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.70.636
- Dependencies - Updated Credfeto.Database to 1.2.54.841
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.25.170
- Dependencies - Updated Credfeto.Random to 1.0.48.655
- Dependencies - Updated Credfeto.Services.Startup to 1.1.48.583

## [0.0.33] - 2024-12-01
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.37.740
- Dependencies - Updated Credfeto.Database to 1.2.53.839

## [0.0.32] - 2024-12-01
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.52.837
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.24.168
- Dependencies - Updated Credfeto.Date to 1.1.43.667
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.69.634
- Dependencies - Updated Credfeto.Random to 1.0.47.653
- Dependencies - Updated Credfeto.Services.Startup to 1.1.47.581

## [0.0.31] - 2024-11-30
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.36.738

## [0.0.30] - 2024-11-30
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.42.665
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.68.632
- Dependencies - Updated Credfeto.Database to 1.2.50.833
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.23.166
- Dependencies - Updated Credfeto.Random to 1.0.46.651
- Dependencies - Updated Credfeto.Services.Startup to 1.1.46.579

## [0.0.29] - 2024-11-29
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.49.831
- Dependencies - Updated Credfeto.Enumeration to 1.2.35.736

## [0.0.28] - 2024-11-29
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.41.663
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.67.630
- Dependencies - Updated Credfeto.Database to 1.2.48.829
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.22.164
- Dependencies - Updated Credfeto.Random to 1.0.45.649
- Dependencies - Updated Credfeto.Services.Startup to 1.1.45.577

## [0.0.27] - 2024-11-29
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.47.827
- Dependencies - Updated Credfeto.Enumeration to 1.2.34.734

## [0.0.26] - 2024-11-28
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.182
- Dependencies - Updated Credfeto.Date to 1.1.40.661
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.66.628
- Dependencies - Updated Credfeto.Random to 1.0.44.647
- Dependencies - Updated Credfeto.Database to 1.2.46.825
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.21.162
- Dependencies - Updated Credfeto.Services.Startup to 1.1.44.575

## [0.0.25] - 2024-11-27
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.33.729
- Dependencies - Updated Credfeto.Database to 1.2.45.820

## [0.0.24] - 2024-11-27
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.181
- Dependencies - Updated Credfeto.Database to 1.2.44.816
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.20.155
- Dependencies - Updated SonarAnalyzer.CSharp to 10.3.0.106239
- Dependencies - Updated Credfeto.Date to 1.1.39.654
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.65.621
- Dependencies - Updated Credfeto.Random to 1.0.43.640
- Dependencies - Updated Credfeto.Services.Startup to 1.1.43.568

## [0.0.23] - 2024-11-26
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.43.812
- Dependencies - Updated Credfeto.Enumeration to 1.2.32.723

## [0.0.22] - 2024-11-25
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.38.650
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.64.617
- Dependencies - Updated Credfeto.Random to 1.0.42.636
- Dependencies - Updated Credfeto.Database to 1.2.42.810
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.19.151
- Dependencies - Updated Credfeto.Services.Startup to 1.1.42.564

## [0.0.21] - 2024-11-24
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.41.807
- Dependencies - Updated Credfeto.Enumeration to 1.2.31.720

## [0.0.20] - 2024-11-24
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.37.647
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.63.614
- Dependencies - Updated Credfeto.Database to 1.2.40.805
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.18.148
- Dependencies - Updated Credfeto.Random to 1.0.41.633
- Dependencies - Updated Credfeto.Services.Startup to 1.1.41.561

## [0.0.19] - 2024-11-24
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.39.803
- Dependencies - Updated Credfeto.Enumeration to 1.2.30.718

## [0.0.18] - 2024-11-23
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.36.645
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.62.612
- Dependencies - Updated Credfeto.Random to 1.0.40.631
- Dependencies - Updated Credfeto.Database to 1.2.38.801
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.17.146
- Dependencies - Updated Credfeto.Services.Startup to 1.1.40.559

## [0.0.17] - 2024-11-23
### Changed
- Dependencies - Updated Credfeto.Database to 1.2.37.799
- Dependencies - Updated Credfeto.Enumeration to 1.2.29.716

## [0.0.16] - 2024-11-23
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.28.714
- Dependencies - Updated Credfeto.Database to 1.2.36.797
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.61.610
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.16.144
- Dependencies - Updated Credfeto.Random to 1.0.39.629
- Dependencies - Updated Credfeto.Services.Startup to 1.1.39.557

## [0.0.15] - 2024-11-22
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.15.141
- Dependencies - Updated Credfeto.Date to 1.1.34.641
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.60.607
- Dependencies - Updated Credfeto.Random to 1.0.38.626
- Dependencies - Updated Credfeto.Services.Startup to 1.1.38.554

## [0.0.14] - 2024-11-21
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.1.26.710

## [0.0.13] - 2024-11-21
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.1.25.705
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.59.603
- Dependencies - Updated Credfeto.Date to 1.1.33.637
- Dependencies - Updated Credfeto.Random to 1.0.37.622
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.14.137
- Dependencies - Updated Credfeto.Services.Startup to 1.1.37.550

## [0.0.12] - 2024-11-20
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.32.629
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.58.593
- Dependencies - Updated Credfeto.Random to 1.0.35.614
- Dependencies - Updated Credfeto.Database to 1.2.35.772
- Dependencies - Updated Credfeto.Enumeration to 1.1.24.699
- Dependencies - Updated Credfeto.Services.Startup to 1.1.35.541
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.12.127
- Dependencies - Updated Meziantou.Analyzer to 2.0.180
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.12.0

## [0.0.11] - 2024-11-15
### Changed
- Dependencies - Updated Nullable.Extended.Analyzer to 1.15.6169
- Dependencies - Updated NSubstitute.Analyzers.CSharp to 1.0.17
- Dependencies - Updated Discord.Net to 3.13.1
- Dependencies - Updated coverlet to 6.0.1
- Dependencies - Updated TeamCity.VSTest.TestAdapter to 1.0.40
- Dependencies - Updated Discord.Net.Analyzers to 3.14.1
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.1.5.315
- Dependencies - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.11
- Dependencies - Updated SonarAnalyzer.CSharp to 9.32.0.97167
- Dependencies - Updated Roslynator.Analyzers to 4.12.9
- Dependencies - Updated xunit.runner.visualstudio to 2.8.2
- Dependencies - Updated xunit to 2.9.2
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.11.1
- Dependencies - Updated Serilog.Enrichers.Environment to 3.0.1
- Dependencies - Updated Serilog.Enrichers.Process to 3.0.0
- Dependencies - Updated Serilog.Enrichers.Thread to 4.0.0
- Dependencies - Updated Serilog.Sinks.Console to 6.0.0
- Dependencies - Updated System.Reactive to 6.0.1
- Dependencies - Updated NSubstitute to 5.3.0
- Dependencies - Updated Serilog.Enrichers.Demystifier to 1.0.3
- Dependencies - Updated xunit.analyzers to 1.17.0
- Dependencies - Updated Credfeto.Date to 1.1.31.603
- Dependencies - Updated Credfeto.Database to 1.2.33.744
- Dependencies - Updated Credfeto.Random to 1.0.34.589
- Dependencies - Updated Credfeto.Services.Startup to 1.1.34.516
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.32.711
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.11.111
- Dependencies - Updated Microsoft.Extensions to 9.0.0
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.57.579
- Dependencies - Updated Credfeto.Enumeration to 1.1.23.685
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.12.19
- Dependencies - Updated Meziantou.Analyzer to 2.0.179
- SDK - Updated DotNet SDK to 9.0.100
- Dependencies - Updated FunFair.Test.Common to 6.1.239.979

## [0.0.10] - 2023-12-24
### Changed
- Switch to use Credfeto.Date
- Dependencies - Updated Mediator to 2.1.7
- Dependencies - Updated DotNet SDK to 7.0.102
- Dependencies - Updated NSubstitute.Analyzers.CSharp to 1.0.16
- Dependencies - Updated Credfeto.Services.Startup to 1.0.0.3
- Dependencies - Updated coverlet to 6.0.0
- Dependencies - Updated FluentValidation to 11.3.0
- Dependencies - Updated NonBlocking to 2.1.2
- Dependencies - Updated NSubstitute to 5.1.0
- Dependencies - Updated Serilog.Enrichers.Environment to 2.3.0
- Dependencies - Updated TwitchLib to 3.9.0
- Dependencies - Updated Credfeto.Services.Startup to 1.1.11.121
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.8.0
- Dependencies - Updated Microsoft.Extensions to 8.0.0
- SDK - Updated DotNet SDK to 8.0.100
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.4.198
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.8.14
- Dependencies - Updated Serilog.Extensions.Logging to 8.0.0
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.1.1.168
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.28.143
- Dependencies - Updated Credfeto.Random to 1.0.15.136
- Dependencies - Updated Discord.Net to 3.13.0
- Dependencies - Updated Serilog.Sinks.Console to 5.0.1
- Dependencies - Updated Roslynator.Analyzers to 4.7.0
- Dependencies - Updated Credfeto.Database to 1.2.3.195
- Dependencies - Updated Nullable.Extended.Analyzer to 1.14.6129
- Dependencies - Updated Meziantou.Analyzer to 2.0.127
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.5.0
- Dependencies - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.9
- Dependencies - Updated SonarAnalyzer.CSharp to 9.16.0.82469
- Dependencies - Updated xunit.analyzers to 1.8.0
- Dependencies - Updated Credfeto.Date to 1.1.9.181
- Dependencies - Updated FunFair.Test.Common to 6.1.23.276
- Dependencies - Updated TeamCity.VSTest.TestAdapter to 1.0.39
- Dependencies - Updated xunit to 2.6.4
- Dependencies - Updated xunit.runner.visualstudio to 2.5.6

## [0.0.8] - 2022-11-13
### Changed
- Changing to Source generated mediators
- Dependencies - Updated Meziantou.Analyzer to 1.0.747
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.5.6

## [0.0.7] - 2022-11-12
### Added
- Ability to generate different messages rather than a single message for each type
- Fluent validation for json config
### Changed
- Dependencies - Updated NonBlocking to 2.1.0
- Dependencies - Updated NSubstitute to 4.4.0
- Dependencies - Updated xunit.analyzers to 1.0.0
- Dependencies - Updated xunit to 2.4.2
- Dependencies - Updated Npgsql to 6.0.6
- Dependencies - Updated SecurityCodeScan.VS2019 to 5.6.7
- Dependencies - Updated Serilog.Sinks.Console to 4.1.0
- Dependencies - Updated FunFair.CodeAnalysis to 5.9.0.1493
- Dependencies - Updated FluentValidation.AspNetCore to 11.2.2
- Dependencies - Updated Credfeto.Extensions.Configuration.Typed.Json to 1.0.4.5
- Dependencies - Updated Discord.Net to 3.8.1
- Dependencies - Updated Philips.CodeAnalysis.DuplicateCodeAnalyzer to 1.1.7
- Changed to use built in shoutout
- Dependencies - Updated MediatR to 11.0.0
- Dependencies - Updated coverlet to 3.2.0
- Dependencies - Updated Roslynator.Analyzers to 4.1.2
- Dependencies - Updated TwitchLib to 3.3.1
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 0.0.2.3
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.4.0
- Dependencies - Updated Microsoft.Extensions to 7.0.0
- Dependencies - Updated SonarAnalyzer.CSharp to 8.48.0.56517
- FF-3881 - Updated DotNet SDK to 7.0.100
- Dependencies - Updated Meziantou.Analyzer to 1.0.746
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.4.27
- Dependencies - Updated FunFair.Test.Common to 6.0.8.2334
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 0.0.8.10

## [0.0.6] - 2022-07-15
### Added
- More generic trigger support
### Changed
- FF-3881 - Updated DotNet SDK to 6.0.302

## [0.0.5] - 2022-07-11
### Changed
- Only allow mod channels to be hosted

## [0.0.4] - 2022-07-11
### Added
- Marbles start detection
### Changed
- FF-3881 - Updated DotNet SDK to 6.0.301

## [0.0.3] - 2022-05-30
### Changed
- Dependencies - Updated Discord.Net to 3.7.1
- Added ability to use JSON serializer decoders to read the settings from appsettings

## [0.0.2] - 2022-05-26
### Added
- Support for ARM64
### Fixed
- Added test to ensure that milestones do not get announced when they are disabled
### Changed
- FF-3881 - Updated DotNet SDK to 6.0.102
- Dependencies - Updated SonarAnalyzer.CSharp to 8.36.0.43782
- Dependencies - Updated SonarAnalyzer.CSharp to 8.36.1.44192
- Dependencies - Updated TeamCity.VSTest.TestAdapter to 1.0.36
- Dependencies - Updated Microsoft.Extensions to 6.0.1
- FF-3881 - Updated DotNet SDK to 6.0.201
- Dependencies - Updated FunFair.Test.Common to 5.9.3.1699
- Dependencies - Updated NonBlocking to 2.0.0
- Dependencies - Updated FunFair.Test.Common to 5.9.4.1729
- Dependencies - Updated Roslynator.Analyzers to 4.1.0
- Dependencies - Updated SonarAnalyzer.CSharp to 8.37.0.45539
- Dependencies - Updated TwitchLib to 3.5.2
- Dependencies - Updated Discord.Net to 3.5.0
- Dependencies - Updated Discord.Net.Analyzers to 3.5.0
- Dependencies - Updated Microsoft.Extensions to 6.0.4
- Dependencies - Updated SonarAnalyzer.CSharp to 8.38.0.46746
- Dependencies - Updated Discord.Net to 3.6.0
- Dependencies - Updated Discord.Net to 3.6.1
- Dependencies - Updated xunit.runner.visualstudio to 2.4.4
- Dependencies - Updated xunit.runner.visualstudio to 2.4.5
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.2.32
- Dependencies - Updated Microsoft.Extensions to 6.0.5
- Dependencies - Updated AsyncFixer to 1.6.0
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.2.0
- Dependencies - Updated SonarAnalyzer.CSharp to 8.39.0.47922
- FF-3881 - Updated DotNet SDK to 6.0.300
- Dependencies - Updated FunFair.Test.Common to 5.9.5.1833

## [0.0.0] - Project created