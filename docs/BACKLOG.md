# Backlog

Ideas agreed for later. Each item says why it waits and what must be true before it is built.

---

## Aadhaar Secure QR verification

**Added:** 2026-10-30 · **Planned:** after Phase 5A (eligibility checks)

**What**
Newer Aadhaar letters and e-Aadhaar carry a Secure QR code that UIDAI signs digitally. The app
can check that signature offline with UIDAI's public key. This proves the Aadhaar is genuine and
unchanged, with no UIDAI login and no licence.

**How it would work**
1. The Sahayak scans the QR code with the phone camera (or the app reads it from an uploaded photo).
2. The server checks the UIDAI signature.
3. The app keeps only what it needs: "signature valid", whether the name matches the family member,
   and the last 4 digits of Aadhaar (as today). Everything else in the QR (photo, address,
   date of birth) is thrown away and never stored or logged.
4. The document gets a "QR verified" mark; the Supervisor still does the final review.

**Before building: legal and privacy (blocking)**
- [ ] The organisation running Yojana Mitra (the "Data Fiduciary") approves the feature.
- [ ] A legal adviser confirms the use fits the Aadhaar Act 2016, UIDAI's rules on offline
      verification and the DPDP Act 2023 / DPDP Rules.
- [ ] Consent text (mr / hi / en) explains what is checked and that nothing else is kept.
- [ ] The privacy notice is updated.

**Developer rules**
- Ask for consent before scanning; record it like the existing consent records.
- Data minimisation: never store or log the full QR content or the full Aadhaar number.
- Audit every verification (ids only).
- Unit tests with UIDAI's published sample QR codes, including a tampered one.

**Not planned (and why)**
- Live Aadhaar OTP / eKYC: only UIDAI-licensed agencies (AUA/KUA) may do it.
- OCR of document photos: privacy (third-party processing) and poor accuracy on phone photos;
  maybe later as a pre-fill helper only, with consent.
- DigiLocker: needs the organisation to register as a requester with DigiLocker / API Setu.
  Strongest option once that approval exists.
