const state = {
  page: 1,
  pageSize: 10,
  sortBy: "createdOn",
  sortDir: "desc"
};

const tbody = document.querySelector("#itemTable tbody");
const pagingText = document.getElementById("pagingText");

function buildQuery(forExport = false) {
  const query = new URLSearchParams();
  const title = document.getElementById("titleFilter").value;
  const titel = document.getElementById("titelFilter").value;
  const description = document.getElementById("descriptionFilter").value;
  if (title) query.set("title", title);
  if (titel) query.set("titel", titel);
  if (description) query.set("description", description);

  const active = document.getElementById("activeFilter").value;
  if (active !== "") query.set("isActive", active);

  const minPrice = document.getElementById("minPrice").value;
  const maxPrice = document.getElementById("maxPrice").value;
  if (minPrice) query.set("minPrice", minPrice);
  if (maxPrice) query.set("maxPrice", maxPrice);

  query.set("sortBy", state.sortBy);
  query.set("sortDir", state.sortDir);
  if (!forExport) {
    query.set("page", state.page);
    query.set("pageSize", state.pageSize);
  }
  return query.toString();
}

async function loadFilterOptions() {
  const response = await fetch("/api/items/filter-options");
  if (!response.ok) return;
  const data = await response.json();
  fillDropdown("titleFilter", data.titles || []);
  fillDropdown("titelFilter", data.titels || []);
}

function fillDropdown(id, values) {
  const select = document.getElementById(id);
  const current = select.value;
  select.innerHTML = `<option value="">All</option>`;
  values.forEach((v) => {
    const option = document.createElement("option");
    option.value = v;
    option.textContent = v;
    select.appendChild(option);
  });
  select.value = current;
}

async function loadItems() {
  const response = await fetch(`/api/items?${buildQuery()}`);
  const result = await response.json();
  renderRows(result.records || []);
  pagingText.textContent = `Page ${result.page} of ${result.totalPages || 1} (${result.totalRecords || 0} records)`;
  document.getElementById("prevBtn").disabled = state.page <= 1;
  document.getElementById("nextBtn").disabled = state.page >= (result.totalPages || 1);
}

function renderRows(rows) {
  tbody.innerHTML = "";
  if (!rows.length) {
    const tr = document.createElement("tr");
    tr.innerHTML = `<td colspan="8">No items found</td>`;
    tbody.appendChild(tr);
    return;
  }

  rows.forEach((item) => {
    const tr = document.createElement("tr");
    tr.innerHTML = `
      <td>${item.shopItemId}</td>
      <td>${item.title}</td>
      <td>${item.titel}</td>
      <td>${item.description}</td>
      <td>${Number(item.price).toFixed(2)}</td>
      <td>${item.isActive ? "Active" : "Inactive"}</td>
      <td><a href="editor.html?id=${item.shopItemId}&return=overview">View more</a></td>
      <td><button type="button" class="delete-row-btn" data-id="${item.shopItemId}" title="Delete this record" aria-label="Delete record">🗑</button></td>
    `;
    tbody.appendChild(tr);
  });

  tbody.querySelectorAll(".delete-row-btn").forEach((btn) => {
    btn.addEventListener("click", async () => {
      const id = btn.dataset.id;
      const confirmed = confirm("Are you sure? do you want to permanently delete this record?");
      if (!confirmed) return;

      const response = await fetch(`/api/items/${id}`, { method: "DELETE" });
      if (!response.ok) {
        alert("Delete failed.");
        return;
      }

      loadFilterOptions().then(loadItems);
    });
  });
}

document.getElementById("applyFilterBtn").addEventListener("click", () => {
  state.page = 1;
  loadItems();
});

document.getElementById("backHomeBtn").addEventListener("click", () => {
  window.location.href = "index.html";
});

document.getElementById("newItemBtn").addEventListener("click", () => {
  window.location.href = "editor.html?return=overview";
});

document.getElementById("prevBtn").addEventListener("click", () => {
  if (state.page > 1) state.page -= 1;
  loadItems();
});

document.getElementById("nextBtn").addEventListener("click", () => {
  state.page += 1;
  loadItems();
});

document.getElementById("pageSizeSelect").addEventListener("change", (e) => {
  state.pageSize = Number(e.target.value);
  state.page = 1;
  loadItems();
});

document.querySelectorAll("th.sortable").forEach((th) => {
  th.addEventListener("click", () => {
    const nextSortBy = th.dataset.sort;
    if (state.sortBy === nextSortBy) {
      state.sortDir = state.sortDir === "asc" ? "desc" : "asc";
    } else {
      state.sortBy = nextSortBy;
      state.sortDir = "asc";
    }
    loadItems();
  });
});

document.getElementById("exportBtn").addEventListener("click", () => {
  window.open(`/api/items/export?${buildQuery(true)}`, "_blank");
});

["titleFilter", "titelFilter", "descriptionFilter", "activeFilter"].forEach((id) => {
  document.getElementById(id).addEventListener("change", () => {
    state.page = 1;
    loadItems();
  });
});

document.getElementById("descriptionFilter").addEventListener("keyup", (e) => {
  if (e.key === "Enter") {
    state.page = 1;
    loadItems();
  }
});

loadFilterOptions().then(loadItems);
