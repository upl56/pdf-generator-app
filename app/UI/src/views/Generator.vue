<template>
  <div
    class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-2 gap-6 p-6"
    data-testid="main-section"
  >
    <!-- Submission PDF box -->
    <div class="col-span-full bg-white p-4 rounded border border-gray-200 shadow-sm">
      <h3 class="text-lg font-semibold text-gray-900 mb-2">Submission Summary PDF</h3>
      <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
        <div class="md:col-span-1">
          <label for="feTitle" class="block text-sm font-medium text-gray-700 mb-1">Main Title</label>
          <input id="feTitle" v-model="feTitle" type="text" class="w-full px-3 py-2 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500" />
        </div>
        <div class="md:col-span-1">
          <label for="feSubtitle1" class="block text-sm font-medium text-gray-700 mb-1">Subtitle 1</label>
          <input id="feSubtitle1" v-model="feSubtitle1" type="text" class="w-full px-3 py-2 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500" />
        </div>
        <div class="md:col-span-1">
          <label for="feSubtitle2" class="block text-sm font-medium text-gray-700 mb-1">Subtitle 2</label>
          <input id="feSubtitle2" v-model="feSubtitle2" type="text" class="w-full px-3 py-2 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500" />
        </div>
      </div>

      <div class="mt-4">
        <div class="flex items-center justify-between mb-2">
          <h4 class="text-sm font-semibold text-gray-800 m-0">Question/Answer Pairs</h4>
          <button @click="addFePair" class="px-2 py-1 text-sm bg-blue-600 text-white rounded">+ Add Row</button>
        </div>
        <div class="space-y-2">
          <div v-for="(row, idx) in fePairs" :key="idx" class="grid grid-cols-1 md:grid-cols-5 gap-2 items-end">
            <div class="md:col-span-2">
              <label :for="`feKey-${idx}`" class="block text-xs font-medium text-gray-600 mb-1">Question</label>
              <input :id="`feKey-${idx}`" v-model="row.key" type="text" class="w-full px-3 py-2 border border-gray-300 rounded" />
            </div>
            <div class="md:col-span-3">
              <label :for="`feVal-${idx}`" class="block text-xs font-medium text-gray-600 mb-1">Answer</label>
              <input :id="`feVal-${idx}`" v-model="row.value" type="text" class="w-full px-3 py-2 border border-gray-300 rounded" />
            </div>
            <div class="md:col-span-5 flex justify-end">
              <button @click="removeFePair(idx)" class="px-2 py-1 text-sm bg-gray-200 rounded">Remove</button>
            </div>
          </div>
        </div>
      </div>

      <div class="mt-4">
        <button @click="generateFeSubmissionPdf" class="px-3 py-2 bg-green-600 text-white rounded">Generate Submission Summary PDF</button>
      </div>
    </div>

    <!-- Custom Memo builder -->
    <div class="col-span-full bg-white p-4 rounded border border-gray-200">
      <h3 class="text-lg font-semibold text-gray-900 mb-2">Custom Memo PDF</h3>

      <!-- Fields in the exact PDF order -->
      <div class="grid grid-cols-1 gap-4 mt-2">
        <!-- 1) Memo content (multiple paragraphs allowed) -->
        <div>
          <label for="memoText" class="block text-xs font-medium text-gray-600 mb-1">Memo Text (paragraphs separated by new lines)</label>
          <textarea id="memoText" v-model="memoText" rows="4" class="w-full px-3 py-2 border border-gray-300 rounded focus:outline-none"></textarea>
        </div>

        <!-- 2) Signature image selection -->
        <div class="grid grid-cols-1 md:grid-cols-3 gap-3">
          <div class="md:col-span-1">
            <label for="signatureChoice" class="block text-xs font-medium text-gray-600 mb-1">Signature Image</label>
            <select id="signatureChoice" v-model="signatureChoice" @change="onSignatureChoiceChange" class="w-full px-3 py-2 border border-gray-300 rounded">
              <option value="">Select a signature...</option>
              <option v-for="sig in availableSignatures" :key="sig.value" :value="sig.value">
                {{ sig.label }}
              </option>
              <option value="custom">Custom URL...</option>
            </select>
          </div>
        <!-- 2b) Logo image selection -->
        <div class="grid grid-cols-1 md:grid-cols-3 gap-3">
          <div class="md:col-span-1">
            <label for="logoChoice" class="block text-xs font-medium text-gray-600 mb-1">Logo Image</label>
            <select id="logoChoice" v-model="logoChoice" class="w-full px-3 py-2 border border-gray-300 rounded">
              <option value="">Select a logo...</option>
              <option v-for="logo in availableLogos" :key="logo.value" :value="logo.value">
                {{ logo.label }}
              </option>
              <option value="custom">Custom URL...</option>
            </select>
          </div>
          <div class="md:col-span-2" v-if="logoChoice === 'custom'">
            <label for="customLogoUrl" class="block text-xs font-medium text-gray-600 mb-1">Custom Logo Image URL</label>
            <input id="customLogoUrl" v-model="customLogoUrl" type="url" placeholder="https://.../logo.png" class="w-full px-3 py-2 border border-gray-300 rounded" />
          </div>
        </div>
          <div class="md:col-span-2" v-if="signatureChoice === 'custom'">
            <label for="customSignatureUrl" class="block text-xs font-medium text-gray-600 mb-1">Custom Signature Image URL</label>
            <input id="customSignatureUrl" v-model="customSignatureUrl" type="url" placeholder="https://.../signature.png" class="w-full px-3 py-2 border border-gray-300 rounded" />
          </div>
        </div>

        <!-- 3) Name (bold) -->
        <div>
          <label for="signatureName" class="block text-xs font-medium text-gray-600 mb-1">Signature Name</label>
          <input id="signatureName" v-model="signatureName" type="text" class="w-full px-3 py-2 border border-gray-300 rounded" />
        </div>

        <!-- 4) Title -->
        <div>
          <label for="signatureTitle" class="block text-xs font-medium text-gray-600 mb-1">Title</label>
          <input id="signatureTitle" v-model="signatureTitle" type="text" class="w-full px-3 py-2 border border-gray-300 rounded" />
        </div>

        <!-- 5) Office (with bottom spacing in PDF) -->
        <div>
          <label for="officeName" class="block text-xs font-medium text-gray-600 mb-1">Office</label>
          <input id="officeName" v-model="officeName" type="text" class="w-full px-3 py-2 border border-gray-300 rounded" />
        </div>

        <!-- 6) Phone -->
        <div>
          <label for="phoneNumber" class="block text-xs font-medium text-gray-600 mb-1">Phone</label>
          <input id="phoneNumber" v-model="phoneNumber" type="text" class="w-full px-3 py-2 border border-gray-300 rounded" />
        </div>

        <!-- 7) Address -->
        <div>
          <label for="address" class="block text-xs font-medium text-gray-600 mb-1">Address</label>
          <input id="address" v-model="address" type="text" class="w-full px-3 py-2 border border-gray-300 rounded" />
        </div>

        <!-- 8) Contact info line -->
        <div>
          <label for="contactInfo" class="block text-xs font-medium text-gray-600 mb-1">Contact Info Line</label>
          <input id="contactInfo" v-model="contactInfo" type="text" class="w-full px-3 py-2 border border-gray-300 rounded" />
        </div>

        <!-- Download button -->
        <div class="flex gap-2 mt-4">
          <button
            @click="downloadCustomMemoPdf"
            :disabled="!memoText.trim()"
            class="px-3 py-2 bg-orange-600 text-white rounded disabled:bg-gray-400"
          >Download Memo PDF</button>
        </div>
      </div>

      <p v-if="statusMessage" class="mt-3 text-sm" :class="statusMessageType === 'error' ? 'text-red-700' : 'text-green-700'">{{ statusMessage }}</p>
    </div>
    
  </div>
</template>

<script>
// Hardcoded API URL for the generator UI
const API_URL = "https://localhost:7242";

export default {
  components: {},
  data() {
    return {
      // FE submission fields
      feTitle: "Submission Summary Title",
      feSubtitle1: "Submission Summary Subtitle 1",
      feSubtitle2: "Submission Summary Subtitle 2",
      fePairs: /** @type {Array<{key: string, value: string}>} */ ([]),
      // Memo content
      memoText: "MEMORANDUM\n\nTo: Department \n\nSample text",
      // Signature selection
      availableSignatures: /** @type {Array<{value: string, label: string}>} */ ([]),
      signatureChoice: "",
      customSignatureUrl: "",
      // Logo selection
      availableLogos: /** @type {Array<{value: string, label: string}>} */ ([]),
      logoChoice: "",
      customLogoUrl: "",
      // Prefilled contact lines (editable)
      signatureName: "Firstname Lastname, Credential",
      signatureTitle: "Title | Unit Name",
      officeName: "Office Name",
      phoneNumber: "Cell: (333) 333-3333",
      address: "123 N Main St, City, State, ZIP",
      contactInfo: "email@example.com | department.example.com | website.example.com",
      // UI messages
      statusMessage: "",
      statusMessageType: "success",
    };
  },
  mounted() {
    this.loadAvailableSignatures();
    this.loadAvailableLogos();
  },
  methods: {
    async loadAvailableSignatures() {
      // Define known signature files
      const knownSignatures = [
        { filename: "signature_example.png", url: "https://upload.wikimedia.org/wikipedia/commons/9/91/Signature_example.png" },
        // Add more signatures here as they are added
      ];
      
      this.availableSignatures = knownSignatures.map(sig => ({
        value: sig.url,
        label: sig.filename,
      }));
      
      // Set default selection to the signature
      if (this.availableSignatures.length > 0) {
        this.signatureChoice = this.availableSignatures[0].value;
      }
    },
    addFePair() {
      this.fePairs.push({ key: "", value: "" });
    },
    /** @param {number} idx */
    removeFePair(idx) {
      this.fePairs.splice(idx, 1);
    },
    async generateFeSubmissionPdf() {
      const url = `${API_URL}/v1/pdf/submission-fe`;
      try {
        const response = await fetch(url, {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({
            Title: this.feTitle,
            Subtitle1: this.feSubtitle1,
            Subtitle2: this.feSubtitle2,
            Pairs: this.fePairs.map(p => ({ Key: p.key, Value: p.value })),
          }),
        });
        if (!response.ok) throw new Error(`HTTP ${response.status}`);
        const blob = await response.blob();
        this.downloadBlob(blob, `submission_fe_${Date.now()}.pdf`);
        this.showStatus("Submission PDF downloaded");
      } catch (e) {
        const errorMessage = e instanceof Error ? e.message : String(e);
        this.showStatus(`Download failed: ${errorMessage}`, "error");
      }
    },
    async loadAvailableLogos() {
      const knownLogos = [
        { filename: "kalifikazioak_zenbakiekin_eta_koloreekin.png", url: "https://upload.wikimedia.org/wikipedia/commons/d/d2/Kalifikazioak_zenbakiekin_eta_koloreekin.png" },
      ];

      this.availableLogos = knownLogos.map(l => ({
        value: l.url,
        label: l.filename,
      }));

      if (this.availableLogos.length > 0) {
        this.logoChoice = this.availableLogos[0].value;
      }
    },
    /** @param {string} msg */
    showStatus(msg, type = "success") {
      this.statusMessage = msg;
      this.statusMessageType = type;
      window.setTimeout(() => {
        this.statusMessage = "";
      }, 4000);
    },
    onSignatureChoiceChange() {
      // no-op placeholder to enable reactive UI when changing to custom
    },
    async downloadCustomMemoPdf() {
      if (!this.memoText.trim()) {
        this.showStatus("Enter memo text", "error");
        return;
      }

      // Resolve signature URL from dropdown
      let signatureImageUrl = this.signatureChoice;
      if (this.signatureChoice === "custom") {
        signatureImageUrl = this.customSignatureUrl?.trim() || "";
      }
      
      // Ensure we have a valid string for the API
      if (!signatureImageUrl) {
        signatureImageUrl = "https://upload.wikimedia.org/wikipedia/commons/9/91/Signature_example.png";
      }

      // Resolve logo URL
      let logoImageUrl = this.logoChoice;
      if (this.logoChoice === "custom") {
        logoImageUrl = this.customLogoUrl?.trim() || "";
      }
      if (!logoImageUrl) {
        logoImageUrl = "https://upload.wikimedia.org/wikipedia/commons/d/d2/Kalifikazioak_zenbakiekin_eta_koloreekin.png";
      }

      console.log("Using signature URL:", signatureImageUrl);
      const url = `${API_URL}/v1/pdf/memo`;
      try {
        const response = await fetch(url, {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({
            MemoText: this.memoText,
            LogoImageUrl: logoImageUrl,
            SignatureImageUrl: signatureImageUrl,
            SignatureName: this.signatureName,
            SignatureTitle: this.signatureTitle,
            OfficeName: this.officeName,
            PhoneNumber: this.phoneNumber,
            Address: this.address,
            ContactInfo: this.contactInfo,
          }),
        });
        if (!response.ok) throw new Error(`HTTP ${response.status}`);
        const blob = await response.blob();
        this.downloadBlob(blob, `memo_${Date.now()}.pdf`);
        this.showStatus("Memo PDF downloaded");
      } catch (e) {
        const errorMessage = e instanceof Error ? e.message : String(e);
        this.showStatus(`Download failed: ${errorMessage}`, "error");
      }
    },
    /** @param {string} url @param {string} filename */
    triggerDownload(url, filename) {
      const a = document.createElement("a");
      a.href = url;
      a.download = filename;
      a.target = "_blank";
      document.body.appendChild(a);
      a.click();
      document.body.removeChild(a);
      this.showStatus(`${filename} download started`);
    },
    /** @param {Blob} blob @param {string} filename */
    downloadBlob(blob, filename) {
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = filename;
      document.body.appendChild(a);
      a.click();
      document.body.removeChild(a);
      window.URL.revokeObjectURL(url);
    },
  },
};
</script>
