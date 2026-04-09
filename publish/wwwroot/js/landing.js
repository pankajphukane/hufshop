const tilesGrid = document.getElementById("tilesGrid");
const modal = document.getElementById("descModal");
const modalText = document.getElementById("descModalText");
const closeModalBtn = document.getElementById("closeModalBtn");

const PLACEHOLDER_IMAGE =
  "data:image/svg+xml;utf8," +
  encodeURIComponent(
    `<svg xmlns="http://www.w3.org/2000/svg" width="320" height="200">
      <rect width="100%" height="100%" fill="#f3f4f6"/>
      <rect x="14" y="14" width="292" height="172" fill="#ffffff" stroke="#d1d5db"/>
      <text x="50%" y="50%" dominant-baseline="middle" text-anchor="middle"
        font-family="Segoe UI, Arial, sans-serif" font-size="16" fill="#6b7280">No Image</text>
    </svg>`
  );

async function loadTiles() {
  const response = await fetch("/api/items?page=1&pageSize=60&sortBy=createdOn&sortDir=desc");
  if (!response.ok) {
    tilesGrid.innerHTML = "<p>Failed to load items.</p>";
    return;
  }

  const data = await response.json();
  const items = data.records || [];
  if (!items.length) {
    tilesGrid.innerHTML = "<p>No items available.</p>";
    return;
  }

  tilesGrid.innerHTML = "";
  items.forEach((item) => {
    const card = document.createElement("article");
    card.className = "product-card";
    card.innerHTML = `
      <div class="tile-layout">
        <img class="tile-image" src="/api/items/${item.shopItemId}/image" alt="Thumbnail for ${escapeHtml(item.title)}" />
        <div class="tile-meta">
          <h3>${escapeHtml(item.title)}</h3>
          <p><strong>Item #:</strong> ${item.shopItemId}</p>
          <p><strong>Titel:</strong> ${escapeHtml(item.titel)}</p>
          <p><strong>Price:</strong> ${Number(item.price).toFixed(2)}</p>
          <p><strong>Status:</strong> ${item.isActive ? "Active" : "Inactive"}</p>
        </div>
      </div>
      <div class="tile-actions">
        <a class="btn-link secondary" href="editor.html?id=${item.shopItemId}&return=home" title="Open item editor" aria-label="Open item editor">Edit</a>
        <button type="button" class="btn-link more-btn" title="Show full description" aria-label="Show description">More</button>
      </div>
    `;

    const img = card.querySelector(".tile-image");
    img.onerror = () => { img.src = PLACEHOLDER_IMAGE; };

    card.querySelector(".more-btn").addEventListener("click", () => {
      const desc = item.description || item.beschreibung || "No description available.";
      modalText.textContent = desc;
      modal.hidden = false;
    });

    tilesGrid.appendChild(card);
  });
}

function escapeHtml(value) {
  return String(value ?? "")
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll("\"", "&quot;")
    .replaceAll("'", "&#39;");
}

closeModalBtn.addEventListener("click", () => { modal.hidden = true; });
modal.addEventListener("click", (e) => {
  if (e.target === modal) modal.hidden = true;
});

loadTiles();
