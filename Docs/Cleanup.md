# Cleanup

On 30 October the rebuilt image passed offline inspection. Two duplicate package sets, duplicate package lists, a retired headset interface, an unused public model/runtime set and a redundant Git archive were hash-checked and moved to Documents/Bin. The source ISO, current image, retained drivers and extracted Git test package remain. Older image and recovery material remain pending review; previously blocked desktop and Git test fixtures were not moved. These moves do not free space until the owner empties Bin.

Updated 29 October 2026. Documentation records actual results in Markdown; do not recreate raw evidence archives.

The downloaded QNN NuGet package and Visual C++ runtime VSIX were copied to Documents/Bin and SHA-256 verified before their copies on the Validation OS volume were removed. The extracted local runtime and model tests remain for the unresolved NPU accuracy investigation. The QNN package hash matches the recorded source hash; the extracted files have not been replaced.

The four files in the retired Argon analysis folder were moved to Documents/Bin and hash-verified. The combined fix was never run; its restrictions and PairTool guidance are recorded in the agent guide. The original ISO, driver source, earlier deployment candidate, startup helpers and selected test sources remain in the Windows project. The owner subsequently reformatted A:, removing the previous installation and its account state there. The retained candidate predates later physical tests and is not a backup of the previous sign-in or Bluetooth pairing. Old working notes and machine-specific recovery information remain local and are excluded from Git. The format does not reverse earlier review decisions.

The previous installation contained six SurfaceService crash dumps. The owner authorized permanent deletion, but an automatic approval review rejected the deletion command as blocked by policy before it ran. On 29 October the owner independently reformatted A:, and the previous installation and its dump directory are no longer present. The format does not reverse the review decision. Do not place memory dumps in Bin. The cause was not analyzed and future dumps may recur.

## Recycle items

The previous installation contained temporary folders `Browser/Native/app-check` and `Browser/Native/app-check2` through `app-check8`. An automatic review blocked their recursive removal as blocked by policy. The owner subsequently reformatted A:, and the previous installation is no longer present. The format does not reverse the review decision.

The old custom-browser source, builds and design assets are in the owner's Documents/Bin under `Volterra-browser-retired` for the owner to delete manually. The blocked `app-check` directories were excluded from that cleanup. The owner subsequently reformatted A:, removing the previous installation, browser profiles and its active sign-in state there. Chromium application files were separately retained in the project without its profile.

An exploratory .NET SDK first run reported installing a development certificate; a development certificate was present in the user's certificate store, but its earlier state was not checked. It has not been removed or trusted by the project.

Bin is treated as effectively irreversible and the owner performs final emptying. No operating-system rebuild, partition formatting, boot change or driver removal was performed during this cleanup.
On 29 October the duplicate base WIM and 96 screened build logs were hash-verified and moved to Documents/Bin. The identical base WIM and reviewed deployment candidate remain. The final log was moved after its initial pattern matches were identified as public package-token field names. Temporary build files and local historical records were also retained pending review. These files are excluded from Git.

On 29 October the 76 extracted CAB copies and their manifest were moved to Documents/Bin after each CAB was SHA-256 matched against a package on the retained source ISO and every moved file was hash-verified. The reviewed candidate WIM, original ISO, exported drivers and active installation remain.

The redundant Chromium download archive was moved to Documents/Bin after its 258 file entries matched the then-installed browser files by SHA-256. The archive copy was hash-verified before removal from A:. The owner later reformatted A:; the separately retained browser files do not contain the previous profile.

On 29 October, four reviewed, non-sensitive Markdown notes covering fresh validation, PairTool, an older Chromium status and an obsolete deployment summary were moved to Documents/Bin and their destination hashes verified. Current results and practical guidance remain in the hardware matrix, agent guide, Discord video note and fresh image note. The blocked folders and crash dumps were not moved by the cleanup.

The redundant compute investigation and retired browser notes were also reviewed, summarized in current documentation and moved to Documents/Bin with their destination hashes verified. The app references remain while the redesigned apps are unfinished.

A redundant build feature list was moved to Documents/Bin after its entries were compared with the retained feature list and its moved hash was verified. The tested driver source and older candidate remain.

The three failed launcher-image build directories from 29 October were moved to Documents/Bin after their temporary mounts were discarded and checked empty. The two prepared-image copies matched the retained input WIM; the other attempt stopped before agent or account-state staging, and its text outputs were screened for sensitive material. Destination WIM hashes and file counts were checked. The source ISO, retained driver packages, prepared input and current build were preserved. No A: files were changed.

After the CRLF startup repair, the superseded candidate build was moved to Documents/Bin and its WIM hash verified. It was the pre-sign-in image, not a capture of the booted installation. The corrected candidate and required build inputs remain. Startup test fixtures were temporary, contained only mocked commands and were removed by the checker; no test traces were archived.
