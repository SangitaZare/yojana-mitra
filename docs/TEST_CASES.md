# Test cases

Every automated test in the project, what it proves, and how to run it.
Last updated: 2026-10-30 (after Phase 4B).

| Layer | Tool | Count | Speed | Needs |
|---|---|---|---|---|
| Backend unit | xUnit | 45 | < 1 s | nothing |
| Backend integration | xUnit + WebApplicationFactory + LocalDB | 47 | ~25 s | SQL Server LocalDB |
| Angular unit | Vitest + Angular TestBed | 59 | ~10 s | nothing |
| End-to-end (E2E) | Playwright + Chrome | 8 (in 2 stories) | ~2–3 min | API, Angular, dev database, `E2E_PASSWORD` |

"Count" counts every case: a test with 4 example values (`[Theory]` / `it.each`) counts 4 times.

---

## How to run

```powershell
# Backend (from backend/). -c Release avoids files locked by a running API.
dotnet test -c Release
dotnet test -c Release --filter "FullyQualifiedName~Documents"   # only one area

# Angular unit tests (from frontend/)
npm test -- --watch=false

# End-to-end (from frontend/). Set the password once per terminal.
$env:E2E_PASSWORD = "<dev password>"
npm run e2e                     # fast, no window
npm run e2e:watch               # full-screen Chrome, slowed down: watch the whole flow
npm run e2e:ui                  # Playwright UI: best for learning (see below)
npm run e2e:step                # run one click at a time
npx playwright show-report      # report of the last run

# Only one story, or one test by name
npm run e2e:watch -- e2e/documents.spec.ts
npm run e2e:watch -- -g "Anil"

# Slower or faster (milliseconds per action, default 1000)
$env:E2E_SLOWMO = "2000"; npm run e2e:watch
```

### Learning with the E2E tools

| Command | What you see | Good for |
|---|---|---|
| `npm run e2e:watch` | Chrome opens full screen and clicks through the app slowly; the terminal prints each test | Watching the whole flow like a demo |
| `npm run e2e:ui` | A Playwright window: list of tests on the left; click ▶ to run one. The timeline shows every action; click an action to see the page **before and after** it, plus the network calls | Understanding each step; looking back at what happened |
| `npm run e2e:step` | Chrome + the Playwright Inspector. The test stops before the first action; press **Step over** (F10) to run one action at a time, and see the code line being run | Learning exactly which code line does which click |

---

## End-to-end stories (what you will see in the browser)

### `e2e/villagers.spec.ts`: Phase 4A families

1. **Sunita (Sahayak, Shivapur): list, search, village filter, masked profile, languages**
   1. Villagers list shows the 4 Shivapur sample families.
   2. Search "Laxmi" finds only Laxmibai; Clear brings everyone back.
   3. The village filter offers only "All villages" and Shivapur (her village).
   4. Laxmibai's profile: Yojana Patra YM-26-00418, Aadhaar `XXXX XXXX 4821`, mobile `+91 ••••• •3410`, consent recorded, **no** "Delete family" button (Sahayaks may not delete).
   5. Family tab lists her 4 family members.
   6. Language switch: मराठी → हिंदी → EN.
2. **Sunita: register a family (consent first, validation) and add a member**
   1. All fields are locked until the consent box is ticked.
   2. Wrong Aadhaar (`12a4`), a future birth date and a short mobile number show errors.
   3. Correct values → "Family registered. Yojana Patra no. YM-…"; the mobile shows only the last 4 digits.
   4. Add a member: Save stays disabled until consent is given.
   5. Edit the member's occupation.
3. **Rahul (Sahayak, Pimpalgaon) cannot see Shivapur families**: not in his list; opening Laxmibai's address shows "not found".
4. **Kavita (Admin) deletes the test family**: it disappears from search.

### `e2e/documents.spec.ts`: Phase 4B documents

1. **Sunita: register a family and upload documents**
   1. A Windows program renamed to `aadhaar.pdf` is **refused by the server** ("Only PDF, JPG or PNG…").
   2. Upload Aadhaar (photo) and bank passbook (PDF): both "Waiting for check".
   3. The photo opens in the in-app viewer.
   4. Sunita has no "Verification queue" menu item.
2. **Anil (Supervisor): verify one, reject the other**
   1. View the Aadhaar photo, then Verify: it leaves the queue.
   2. Reject the passbook: without a reason → "Write a reason."; with a reason → rejected.
3. **Sunita sees the review and deletes the rejected upload**: "Verified" and "Reason: Account number is not readable"; the verified Aadhaar has **no** delete button; the rejected passbook can be deleted.
4. **Kavita (Admin) deletes the test family** (clean-up).

Test families are named `E2E …` and deleted at the end, so the sample data stays as it is.

**Each story runs as a whole.** Later tests use what the first test created (a new family with a
new name every run). Run alone with `-g`, they are **skipped** with a message, not failed:
run the whole file instead, e.g. `npm run e2e:watch -- e2e/documents.spec.ts`.

---

## Backend unit tests (`backend/tests/YojanaMitra.UnitTests`)

Pure C#: no database, no web server.

**ArchitectureTests**
| Test | Proves |
|---|---|
| Domain_DependsOnNoOtherProject | Clean Architecture: Domain has no project references |
| Application_DependsOnlyOnDomain | Application never references Infrastructure or Api |

**Auth / MenuBuilderTests**: the sidebar menu is built from permissions
| Test | Proves |
|---|---|
| Sahayak_SeesOwnReports_NoVerificationOrAdmin | Sahayak: own reports only, no verification, no admin |
| Supervisor_SeesVerificationQueueAndAllReports | Supervisor: verification queue + all reports |
| Admin_AlsoSeesSchemesAndUsers | Admin: also schemes and users |
| NoPermissions_OnlyDashboard | No permissions → only the dashboard |

**Auth / ValidatorTests**
| Test | Proves |
|---|---|
| Login_MobileMustBeTenDigitIndianNumber (6) | 10 digits starting 6–9; others refused |
| Import_OfficialUrlMustBeHttps (3) | Scheme import accepts only https links |
| Import_RejectsDuplicateCodes | Two schemes with the same code in one import are refused |

**Documents / FileSignaturesTests**
| Test | Proves |
|---|---|
| AllowedFiles_AreRecognisedFromTheirContent (3) | PDF, JPG, PNG recognised from their first bytes |
| OtherFiles_AreRefused (4) | A renamed .exe, HTML, a too-short file and an empty file are refused |

**Documents / DocumentValidatorTests**
| Test | Proves |
|---|---|
| Upload_FileMustBeBetween1ByteAnd5MB (4) | 0 bytes and 5 MB + 1 byte refused; 1 byte and exactly 5 MB accepted |
| Review_RejectionNeedsAReason (4) | Verify needs no reason; reject needs a non-blank reason |

**Households**
| Test | Proves |
|---|---|
| AllAutoMapperProfiles_AreValid | Every DTO property is filled by a mapping |
| ValidPerson_Passes | A correct person passes validation |
| AadhaarLast4_OnlyFourDigits (5) | Only exactly 4 digits (or empty); never a full Aadhaar number |
| DateOfBirth_InTheFuture_Fails | No birth dates in the future |
| DateOfBirth_Today_Passes | A newborn is allowed |
| DateOfBirth_MoreThan120YearsAgo_Fails | Unrealistic ages refused |
| Mobile_TenDigitIndianNumber (4) | Same mobile rule as login |

---

## Backend integration tests (`backend/tests/YojanaMitra.IntegrationTests`)

The real API runs in memory (WebApplicationFactory) against a real test database
(`YojanaMitra_Tests` on LocalDB, rebuilt from the migrations at the start). Each test creates its
own users, so tests never affect each other.

**Health**
| Test | Proves |
|---|---|
| Get_Health_ReturnsHealthy_WithoutSignIn | `/health` works without signing in |

**Auth / LoginTests**
| Test | Proves |
|---|---|
| Login_ValidCredentials_ReturnsAccessToken_AndSafeRefreshCookie | Token returned; refresh cookie is httpOnly, Secure, SameSite=Strict |
| Login_WrongPassword_Returns401ProblemDetails | Wrong password → 401 with a ProblemDetails body |
| Login_UnknownMobile_GetsTheSameAnswerAsWrongPassword | Nobody can find out which numbers have accounts |
| Login_InvalidMobileFormat_Returns400WithFieldError | Bad format → 400 naming the field |
| Login_FiveWrongPasswords_LocksAccountFor15Minutes_EvenForTheRightPassword | Lockout works |
| Login_Success_WritesAuditLog_WithoutPersonalData | Audit row with ids only |

**Auth / TokenTests**
| Test | Proves |
|---|---|
| Me_WithoutToken_Returns401 | Pages need sign-in |
| Me_AsSahayak_ReturnsPermissionsVillagesAndMenu | `/me` returns the right permissions, villages, menu |
| Permissions_AsSahayak_Returns403_AsAdmin_Returns200 | Permission checks on endpoints |
| Me_WithTamperedToken_Returns401 | A changed token is rejected |
| Refresh_WorksOnce_ReuseRevokesAllSessions | Refresh token rotation and theft detection |
| Refresh_WithoutCookie_Returns401 | No cookie, no new token |
| Logout_RevokesRefreshToken_AndClearsCookie | Sign-out really ends the session |

**Auth / RateLimitTests**
| Test | Proves |
|---|---|
| Login_MoreThanLimitPerMinute_Returns429WithRetryAfter | Password guessing is slowed down |
| Refresh_HasItsOwnLimit_AndDoesNotUseUpTheLoginLimit | Page reloads cannot block sign-in (bug found by E2E) |

**Auth / ImportSchemesTests**
| Test | Proves |
|---|---|
| Import_WithoutCredentials_Returns401WithBasicChallenge | Import needs its own credentials |
| Import_WithWrongPassword_Returns401 | Wrong import password refused |
| Import_CreatesNewSchemeInactive_AndNeverTouchesVerifiedPmKisan | Imports never activate a scheme or change a verified one |

**Database / DatabaseSchemaTests**
| Test | Proves |
|---|---|
| Model_HasNoChangesMissingFromMigrations | Nobody forgot to add a migration |
| Seed_OnlyPmKisanIsActiveAndVerified | Seed data is as planned |
| Seed_PmKisanHasTwoIncludeAndSixExcludeRules_OtherSchemesHaveNone | PM-KISAN rules seeded |
| Seed_SahayakCannotDeleteVillagersOrManageSchemes | Permission matrix |
| AadhaarLast4_DatabaseRejectsAnythingButFourDigits (3) | Database check constraint (second line of defence) |
| Household_AllowsOnlyOneHead | Unique index: one head per family |
| Household_DeleteIsSoft_RowKeptButHidden | Soft delete + query filter |

**Households / HouseholdsTests**
| Test | Proves |
|---|---|
| Register_WithConsent_Returns201_WithPatraNumber_AndSavesConsentFirst | Registration + Yojana Patra number + consent record |
| Register_WithoutConsent_Returns400_AndSavesNothing | No consent, no data |
| Register_WithFullAadhaar_Returns400 (2) | Full Aadhaar never accepted |
| Register_InAnotherVillage_Returns403 | Cannot register into another village |
| Get_FamilyFromAnotherVillage_Returns404ForSahayak_200ForAdmin | Village scope; Admin sees all |
| Detail_SendsOnlyLastFourMobileDigits | Full mobile never leaves the server |
| List_SearchesByName_AndPages | Search and paging |
| Delete_NeedsVillagersDelete_AndIsSoft | Only allowed roles delete; delete is soft |
| AddMember_ThenEdit_KeepsMobileWhenLeftEmpty | Editing does not wipe the mobile number |
| Villages_SahayakSeesOnlyOwn_AdminSeesAll | Village list follows the scope |

**Documents / DocumentsTests**
| Test | Proves |
|---|---|
| Upload_Pdf_IsListedOnTheFamily_AndDownloadsUnchanged | Upload → listed → download gives the same bytes; no-store header; random file name outside wwwroot; views audited |
| Upload_FileThatIsNotPdfJpgOrPng_Returns400_EvenWithAPdfName (2) | Renamed .exe and HTML refused; no file left on disk |
| Upload_LargerThan5MB_Returns400 | Size limit |
| OtherVillage_CannotUpload_List_OrOpenFiles_404 | Village scope on every document endpoint |
| Verify_NeedsPermission_NotOwnUpload_AndOnlyOnce | Sahayak 403; own upload 403 (four eyes); second review 409; verified cannot be deleted |
| Reject_NeedsReason_ThenTheWrongUploadCanBeDeleted_WithItsFile | Reason required; reason visible; delete removes the file too |
| Queue_ShowsWaitingDocumentsInOwnVillages_AndMarksOwnUploads | Queue scope and the "your upload" mark |

---

## Angular unit tests (`frontend/src/**/*.spec.ts`)

No browser window and no API: HTTP calls are checked with `HttpTestingController`.

| File | Tests | Proves |
|---|---|---|
| app.spec.ts | 1 | The app starts |
| core/auth/auth.guards.spec.ts | 5 | Signed-out users go to login (and come back); permission pages show "no access" |
| core/auth/auth.interceptor.spec.ts | 6 | Token added only to API calls; on 401 refresh once and retry; on failed refresh sign out; 403 passed through |
| core/auth/auth.service.spec.ts | 6 | Token kept in memory only (never localStorage); one shared refresh; silent sign-in after reload; logout clears everything |
| features/villagers/villagers.service.spec.ts | 3 | Correct URLs, query parameters and request bodies |
| features/documents/documents.service.spec.ts | 8 | Multipart upload; file as Blob; types fetched once; reject sends the reason; file checks (type, size, empty); size text |
| shared/directives/has-permission.directive.spec.ts | 3 | Buttons hidden without permission; updates when the user changes |
| shared/pipes/pipes.spec.ts | 8 | Aadhaar and mobile masking; age (birthday today / tomorrow) |
| shared/validators/family-validators.spec.ts | 10 | Aadhaar last 4 (3 wrong examples); date of birth rules |
| shared/validators/mobile.validator.spec.ts | 9 | 3 good and 5 wrong mobile numbers; empty left to "required" |
