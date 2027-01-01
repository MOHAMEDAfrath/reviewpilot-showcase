# ReviewPilot showcase

Example reviews by [ReviewPilot](https://github.com/MOHAMEDAfrath/reviewpilot-app), a GitHub App that
reviews C# pull requests. Each pull request adds the code of one open-source project, and ReviewPilot
comments on it.

None of this code was written for ReviewPilot, and none of it was used to build or tune it.

**This is a showcase, not a measurement.** These projects were chosen because they probably have something
to find. For a fairer test, see [ReviewPilot on unseen code](https://github.com/MOHAMEDAfrath/reviewpilot-unseen).

## How the code was chosen

The rules were set before searching, and ReviewPilot wasn't run on anything before choosing:

- **6 student and learning projects:** GitHub topics such as `student-project` and `school-project`, web
  apps or APIs, MIT licence, 0 to 5 stars, created after 2023, newest update first, one per author.
- **4 training apps that are insecure on purpose:** MIT, Apache or BSD licence, most stars first, one per author.

Nothing is swapped afterwards, whatever the result is.

ReviewPilot reads at most 20 files of a pull request. From larger projects, only 20 C# files are here:
controllers first, then services, data access and the rest, in alphabetical order. Tests, migrations and
generated code are left out, so the code doesn't build on its own.

## Where the code comes from

All of it belongs to its authors and is used under their MIT licence. Each folder on `main` has the
project's own licence file, and the code is in the pull requests.

**Student and learning projects**

| Folder | Project | What it is | C# files |
|---|---|---|---|
| `payment-system` | [BalciAbdulkadir/Security_Payment_System](https://github.com/BalciAbdulkadir/Security_Payment_System/tree/eb42a5bf5abaec47ae3be60cbe29f09f828ec9bf) | a payment website with roles | 20 of 23 |
| `flashcards` | [sirbuig/FMINATORUL](https://github.com/sirbuig/FMINATORUL/tree/1ffb31e71415dbb96e4c873f189fb5eaf40dfa6e) | AI flashcards for studying | 20 of 35 |
| `school-admin` | [Gakbo/ASPNET-WebForms-School-Admin](https://github.com/Gakbo/ASPNET-WebForms-School-Admin/tree/08dcff6988a4675c6112565444826e52d6993b0d) | a site to manage students and courses | 6 of 6 |
| `vaccination-planner` | [tworekrobert/vaccination-programme-planner](https://github.com/tworekrobert/vaccination-programme-planner/tree/a3b34c03d9d26befb7a17de35025176a05733f78) | vaccination schedules for a clinic | 20 of 35 |
| `legacy-hero` | [jul1xn/school-agile-legacy-hero](https://github.com/jul1xn/school-agile-legacy-hero/tree/f38819b187fdeed503f0a236f0db7f3919a7628d) | a school team project | 20 of 60 |
| `payments-lab` | [askrinnik/PaymentsLab](https://github.com/askrinnik/PaymentsLab/tree/53e6c3c666293d5d5397de8b3aa4915dc93e7cf9) | a payments API | 19 of 19 |

**Insecure on purpose: never run these on a public server**

| Folder | Project | What it is | C# files |
|---|---|---|---|
| `dvta` | [srini0x00/dvta](https://github.com/srini0x00/dvta/tree/c865a6ff41597fabf0cc1739e93baf9e3e471a9f) | a desktop app that is insecure on purpose | 7 of 7 |
| `dvcsharp-api` | [appsecco/dvcsharp-api](https://github.com/appsecco/dvcsharp-api/tree/76c1de3c9d8d9c2e8ec0b50abe3b198a4330d7fc) | an API that is insecure on purpose | 17 of 17 |
| `razor-vulnerable-app` | [cnotin/RazorVulnerableApp](https://github.com/cnotin/RazorVulnerableApp/tree/780350f7f94474f6392fdcac6d27f7333e5bd584) | a website that is insecure on purpose | 4 of 4 |
| `owasp4net` | [BartJolling/owasp4net](https://github.com/BartJolling/owasp4net/tree/dcddd9f9da04ba603beea569851175c22e5303f1) | a website that is insecure on purpose | 13 of 13 |

Thank you to the authors for sharing their work. The comments are written by a tool and can be wrong.
They show what ReviewPilot does, and say nothing about the authors or their skills.
