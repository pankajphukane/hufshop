const url = new URL(window.location.href);
const itemId = url.searchParams.get("id");
const returnTo = getReturnTarget();
const msg = document.getElementById("formMessage");
const preview = document.getElementById("imagePreview");
let selectedPreviewObjectUrl = null;
const PLACEHOLDER_IMAGE =
  "data:image/svg+xml;utf8," +
  encodeURIComponent(
    `<svg xmlns="http://www.w3.org/2000/svg" width="280" height="180">
      <rect width="100%" height="100%" fill="#f2f4f7"/>
      <rect x="15" y="15" width="250" height="150" fill="#ffffff" stroke="#c8ced8"/>
      <text x="50%" y="50%" dominant-baseline="middle" text-anchor="middle"
        font-family="Segoe UI, Arial, sans-serif" font-size="16" fill="#6b7280">No image uploaded</text>
    </svg>`
  );

preview.src = PLACEHOLDER_IMAGE;
preview.onerror = () => {
  preview.src = PLACEHOLDER_IMAGE;
};

function getReturnTarget() {
  const route = (url.searchParams.get("return") || "").toLowerCase();
  if (route === "home") return "index.html";
  if (route === "overview") return "overview.html";

  const ref = document.referrer.toLowerCase();
  if (ref.includes("/index.html")) return "index.html";
  return "overview.html";
}

function itemPayload() {
  return {
    title: document.getElementById("title").value.trim(),
    titel: document.getElementById("titel").value.trim(),
    beschreibung: document.getElementById("beschreibung").value.trim(),
    description: document.getElementById("description").value.trim(),
    price: Number(document.getElementById("price").value || 0),
    isActive: document.getElementById("isActive").checked,
    userName: document.getElementById("userName").value.trim() || "admin"
  };
}

function showMessage(text, isError = false) {
  msg.textContent = text;
  msg.style.color = isError ? "#b00020" : "#1d5f1d";
}

async function loadItem() {
  if (!itemId) return;
  const response = await fetch(`/api/items/${itemId}`);
  if (!response.ok) return;
  const data = await response.json();

  document.getElementById("itemId").value = data.shopItemId;
  document.getElementById("title").value = data.title || "";
  document.getElementById("titel").value = data.titel || "";
  document.getElementById("beschreibung").value = data.beschreibung || "";
  document.getElementById("description").value = data.description || "";
  document.getElementById("price").value = data.price ?? 0;
  document.getElementById("isActive").checked = !!data.isActive;

  preview.src = `/api/items/${itemId}/image`;
}

async function saveItem() {
  const payload = itemPayload();
  if (!payload.title || !payload.titel || !payload.beschreibung || !payload.description) {
    showMessage("Please fill all required fields.", true);
    return;
  }

  const isUpdate = Boolean(itemId);
  const endpoint = isUpdate ? `/api/items/${itemId}` : "/api/items";
  const method = isUpdate ? "PUT" : "POST";

  const response = await fetch(endpoint, {
    method,
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(payload)
  });

  if (!response.ok) {
    showMessage("Save failed.", true);
    return;
  }

  const saved = await response.json();
  const effectiveId = isUpdate ? itemId : saved.shopItemId;
  await uploadImageIfSelected(effectiveId);
  showMessage("Item saved successfully. Redirecting...");
  setTimeout(() => {
    window.location.href = returnTo;
  }, 350);
}

async function uploadImageIfSelected(id) {
  const fileInput = document.getElementById("imageFile");
  if (!fileInput.files.length) return;
  const formData = new FormData();
  formData.append("file", fileInput.files[0]);
  await fetch(`/api/items/${id}/image`, { method: "POST", body: formData });
}

async function deleteItem() {
  if (!itemId) return;
  if (!confirm("Are you sure? do you want to permanently delete this record?")) return;

  const response = await fetch(`/api/items/${itemId}`, { method: "DELETE" });
  if (!response.ok) {
    showMessage("Delete failed.", true);
    return;
  }

  window.location.href = returnTo;
}

document.getElementById("backBtn").addEventListener("click", () => {
  window.location.href = returnTo;
});
document.getElementById("saveBtn").addEventListener("click", saveItem);
document.getElementById("deleteBtn").addEventListener("click", deleteItem);
document.getElementById("imageFile").addEventListener("change", (e) => {
  const file = e.target.files?.[0];
  if (!file) return;

  if (selectedPreviewObjectUrl) {
    URL.revokeObjectURL(selectedPreviewObjectUrl);
  }
  selectedPreviewObjectUrl = URL.createObjectURL(file);
  preview.src = selectedPreviewObjectUrl;
});

loadItem();
