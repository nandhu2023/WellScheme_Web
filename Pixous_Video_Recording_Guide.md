# Pixous Scheme Management Portal: Video Demo Script & Recording Guide

This document provides the exact **timestamped narration script**, **URL checklist**, and **step-by-step recording instructions** to produce or present a high-definition video walkthrough demonstrating all recent portal features.

---

## 🎬 1. Quick Screen Recording Options (Windows)

You can record the video in 1080p 60fps using any of the following tools:

1. **Windows Built-in Screen Recorder (Xbox Game Bar - Recommended)**:
   - Press **`Win + Alt + R`** to start recording immediately.
   - Press **`Win + Alt + R`** again to stop.
   - Video is automatically saved in your `Videos\Captures` folder.
2. **Interactive Video Player (Zero Setup)**:
   - Double-click [Pixous_Video_Demo_Player.html](file:///c:/Users/logup/Downloads/Client%20Product%20Demo/Pixous-scheme-main/Pixous-scheme-main/Pixous_Video_Demo_Player.html) in your browser.
   - It features an auto-playing simulated player with timeline scrubbing, chapter bookmarks, animated cursor clicks, and subtitles.

---

## ⏱️ 2. Timestamped Video Chapter Screenplay

Total Runtime: **Approx. 2 minutes 40 seconds**

```mermaid
flowchart LR
    C1["0:00 - 0:30<br/>Chapter 1: Text & Sliders"] --> C2["0:30 - 0:55<br/>Chapter 2: Logos & Remove"]
    C2 --> C3["0:55 - 1:15<br/>Chapter 3: Logo Resizing"]
    C3 --> C4["1:15 - 1:45<br/>Chapter 4: Eligibility & Not Eligible Modal"]
    C4 --> C5["1:45 - 2:10<br/>Chapter 5: PIXOUS Prefix & Submit"]
    C5 --> C6["2:10 - 2:40<br/>Chapter 6: Multi-Tier Approval Flow"]
```

---

### Scene 1: Dynamic Hero Text & Slider Configuration (0:00 – 0:30)
* **Route / URL:** `http://localhost:5002/Settings/GeneralConfiguration` & `http://localhost:5002/`
* **Role Logged In:** `SUPERADMIN`
* **On-Screen Action:**
  1. Open General Configuration.
  2. Point to the **Hero Title (English)** and **Hero Title (Tamil)** text inputs.
  3. Modify the English title: *"Welcome to Pixous Scheme Management Portal"* and Tamil title: *"பிக்சஸ் திட்ட மேலாண்மை போர்ட்டலுக்கு வரவேற்கிறோம்"*.
  4. Point to the **Slider Images (1, 2, 3)** cards showing active banners.
  5. Click **[Save Configuration]** & switch to the Home page to show dynamic binding without client-side JavaScript overwriting.
* **Voiceover / Narration:**
  > *"Welcome to the Pixous Scheme Portal demonstration. In this release, the landing page hero banner is fully dynamic. Administrators can configure both English and Tamil hero titles and subtitles directly from General Configuration. Client-side localization scripts now dynamically bind from the database model, ensuring that customized text and multi-banner sliders persist seamlessly across language switches."*

---

### Scene 2: Mandatory Logos, Favicon & [Remove] Feature (0:30 – 0:55)
* **Route / URL:** `http://localhost:5002/Settings/GeneralConfiguration#assets`
* **Role Logged In:** `SUPERADMIN`
* **On-Screen Action:**
  1. Scroll to the **Branding Assets** section.
  2. Highlight the **Mandatory \*** badges on:
     - **Application Logo**
     - **Favicon (.ico, .png)**
     - **Application Loader Logo**
  3. Show the **Optional** badge on **Header Left Logo** and **Header Right Logo**.
  4. Click the **[Remove]** button on an uploaded asset to demonstrate instant restoration of the default system logo or clean removal without broken image placeholders.
* **Voiceover / Narration:**
  > *"Next, we examine branding assets. Critical portal elements—specifically the Application Logo, Favicon, and Animated Loader Logo—are now designated with mandatory indicators to ensure brand compliance. Furthermore, all 8 asset upload cards now include a 1-click 'Remove' button. Mandatory assets safely restore default system graphics upon deletion, while optional header logos cleanly omit without rendering broken HTML image tags."*

---

### Scene 3: Logo Sizing Reduction on Login & Form Views (0:55 – 1:15)
* **Route / URL:** `http://localhost:5002/Account/Login` & `http://localhost:5002/Application/Form`
* **Role Logged In:** Guest / Applicant
* **On-Screen Action:**
  1. Open the Applicant & Officer Login page.
  2. Highlight the refined **48px logo height** in the top card.
  3. Notice that credentials fields (Mobile / Password) and action buttons appear immediately above the fold without vertical scroll bars.
* **Voiceover / Narration:**
  > *"On the authentication and application entry screens, branding logo dimensions have been constrained to an optimal 48-pixel height. This resolves previous layout displacement issues, ensuring input controls and sign-in buttons remain instantly visible above the fold on all device viewports."*

---

### Scene 4: Eligibility Check, 500 Error Fix & "Not Eligible" Modal (1:15 – 1:45)
* **Route / URL:** `http://localhost:5002/Eligibility/Check`
* **Role Logged In:** Applicant
* **On-Screen Action:**
  1. Navigate to the scheme eligibility wizard.
  2. Select **EDP Entrepreneurship Scheme**.
  3. Test with non-matching criteria:
     - Community: *General / OC* (Scheme requires SC/ST).
     - Age: *48 Years* (Scheme maximum limit: 45 Years).
  4. Click **[Check Eligibility]**.
  5. Verify that the previous **500 Internal Server Error** is resolved.
  6. Highlight the prominent **"Application Not Eligible"** dialog modal detailing exact criteria violations.
* **Voiceover / Narration:**
  > *"Here on the Eligibility verification screen, the previous 500 null reference exception has been completely resolved. When an applicant submits details that do not satisfy the scheme rules—such as age ceiling or community targeting—the engine intercepts the submission gracefully and displays a clear 'Not Eligible' modal informing the citizen of the exact qualification criteria and alternative schemes."*

---

### Scene 5: Application Submission & `PIXOUS-` Prefix Generation (1:45 – 2:10)
* **Route / URL:** `http://localhost:5002/Application/Submit`
* **Role Logged In:** Applicant
* **On-Screen Action:**
  1. Fill eligible beneficiary credentials.
  2. Submit the form.
  3. Highlight the newly generated Application Number: **`PIXOUS-2026-00042`**.
  4. Show reference in `EDPBAL.cs` (`masterdetails.Prefix = "Pixous"`).
  5. Click **[Download Acknowledgement Slip]** to preview branded PDF.
* **Voiceover / Narration:**
  > *"When an eligible applicant submits their finalized dossier, the backend transaction in EDPBAL now dynamically attaches the official 'PIXOUS' prefix. All legacy references have been migrated in the database, generating clean serial identifiers like PIXOUS-2026-00042 along with SMS confirmation and instant PDF acknowledgement downloads."*

---

### Scene 6: Multi-Tier Approval Workflow (2:10 – 2:40)
* **Route / URL:** `http://localhost:5002/Workflow/ApprovalQueue`
* **Roles Logged In:** Scrutiny Officer $\rightarrow$ District Manager $\rightarrow$ Bank Manager
* **On-Screen Action:**
  1. **Scrutiny Officer (SO):** Review uploaded Aadhaar & caste certificates, click **[Verify Documents]**.
  2. **District Manager (DM):** Inspect verified case, select lending bank (*State Bank of India*), click **[Forward to Lending Bank]**.
  3. **Bank Manager (BM):** Open bank queue, enter sanctioned loan amount and click **[Approve Sanction]**.
  4. Display status progression: `SUBMITTED` $\rightarrow$ `RECOMMENDED` $\rightarrow$ `BANK SANCTIONED`.
* **Voiceover / Narration:**
  > *"Finally, we demonstrate the end-to-end multi-tier approval pipeline. Scrutiny Officers inspect uploaded documentation, District Managers forward verified cases to chosen bank branches, and Bank Managers execute credit appraisal and loan sanctioning. Every state transition is recorded in an immutable audit trail, providing full governance from citizen submission to subsidy disbursal."*

---

## 📁 3. Deliverable Links

| Item | Location |
| :--- | :--- |
| **Interactive Video Demo Player** | [Pixous_Video_Demo_Player.html](file:///c:/Users/logup/Downloads/Client%20Product%20Demo/Pixous-scheme-main/Pixous-scheme-main/Pixous_Video_Demo_Player.html) |
| **Video Production Script (Markdown)** | [Pixous_Video_Recording_Guide.md](file:///c:/Users/logup/Downloads/Client%20Product%20Demo/Pixous-scheme-main/Pixous-scheme-main/Pixous_Video_Recording_Guide.md) |
| **Unit Test Document (Excel)** | [Pixous_Scheme_Portal_Unit_Test_Document.xls](file:///c:/Users/logup/Downloads/Client%20Product%20Demo/Pixous-scheme-main/Pixous-scheme-main/Pixous_Scheme_Portal_Unit_Test_Document.xls) |
| **Portal User Login Credentials** | [Pixous_Portal_User_Logins.xlsx](file:///C:/Users/logup/.gemini/antigravity/brain/6a927079-f77a-4b14-8440-934fb85a7288/Pixous_Portal_User_Logins.xlsx) |
