const foodTable = document.getElementById("foodTable");
const orderTable = document.getElementById("orderTable");
const addFoodWindow = document.getElementById("addFoodWindow");
const addForm = document.getElementById("addForm");
const deleteFoodWindow = document.getElementById("deleteFoodWindow");

const apiEssen = "http://localhost:5055/api/essen";
const apiBestellung = "http://localhost:5055/api/bestellung";

let aktuelleId = 0;

document.getElementById("addFood").addEventListener("click", function() {
    addFoodWindow.style.display = "block";
});

document.getElementById("closeAddWindow").addEventListener("click", function() {
    addFoodWindow.style.display = "none";
});

document.getElementById("deleteFoodNo").addEventListener("click", function() {
    deleteFoodWindow.style.display = "none";
});

addForm.addEventListener("submit", async function(event) {
    event.preventDefault();
    await fetch(apiEssen, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            name: document.getElementById("addMeal").value,
            preis: Number(document.getElementById("addPrice").value),
            vegetarisch: document.getElementById("addVegetable").checked
        })
    });
    addFoodWindow.style.display = "none";
    addForm.reset();
    loadFoodList();
});

function openDelete(id) {
    aktuelleId = id;
    deleteFoodWindow.style.display = "block";
}

document.getElementById("deleteFoodYes").addEventListener("click", async function() {
    await fetch(apiEssen + "/" + aktuelleId, { method: "DELETE" });
    deleteFoodWindow.style.display = "none";
    loadFoodList();
});

async function addToOrder(id) {
    await fetch(apiBestellung + "/" + id, { method: "POST" });
    loadOrder();
}

async function loadOrder() {
    const response = await fetch(apiBestellung);
    const bestellung = await response.json();

    orderTable.innerHTML = "";
    bestellung.forEach(function(bestellung) {
        const row = document.createElement("tr");
        row.innerHTML = `
            <td>${bestellung.menge}</td>
            <td>${bestellung.name}</td>
            <td>${bestellung.preis}€</td>
            <td>${(bestellung.preis * bestellung.menge)}€</td>
            <td><button type="button" onclick="deleteFromOrder(${bestellung.id})">Delete</button></td>
        `;
        orderTable.appendChild(row);
    });
}

async function deleteFromOrder(id) {
    await fetch(apiBestellung + "/" + id, { method: "DELETE" });
    loadOrder();
}

async function loadFoodList() {
    const response = await fetch(apiEssen);
    const gerichte = await response.json();

    foodTable.innerHTML = "";

    gerichte.forEach(function(gericht, index) {
        const row = document.createElement("tr");

        row.innerHTML = `
            <td>${index + 1}</td>
            <td>${gericht.name}</td>
            <td>${gericht.preis}€</td>
            <td>${gericht.vegetarisch ? "Ja" : "Nein"}</td>
            <td>
                <button type="button" onclick="addToOrder(${gericht.id})">Add to Order</button>
                <button type="button" onclick="openDelete(${gericht.id})">Delete</button>
            </td>
        `;

        foodTable.appendChild(row);
    });
    loadOrder();
}
loadFoodList();
