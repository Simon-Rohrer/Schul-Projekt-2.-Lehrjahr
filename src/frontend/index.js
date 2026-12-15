const foodTableBody = document.getElementById("foodTableBody");
const orderTableBody = document.getElementById("orderTableBody");
const addFoodWindow = document.getElementById("addFoodWindow");
const addForm = document.getElementById("addForm");
const deleteFoodWindow = document.getElementById("deleteFoodWindow");

const API = "http://localhost:5055/api/essen";
const API_BESTELLUNG = "http://localhost:5055/api/bestellung";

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
    await fetch(API, {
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
    await fetch(API + "/" + aktuelleId, { method: "DELETE" });
    deleteFoodWindow.style.display = "none";
    loadFoodList();
});

async function addToOrder(id) {
    await fetch(API_BESTELLUNG + "/" + id, { method: "POST" });
    loadOrder();
}

async function loadOrder() {
    const response = await fetch(API_BESTELLUNG);
    const bestellung = await response.json();

    orderTableBody.innerHTML = "";
    bestellung.forEach(b => {
        const row = document.createElement("tr");
        row.innerHTML = `
            <td>${b.menge}</td>
            <td>${b.name}</td>
            <td>${b.preis}€</td>
            <td>${(b.preis * b.menge).toFixed(2)}€</td>
            <td><button type="button" onclick="deleteFromOrder(${b.id})">Delete</button></td>
        `;
        orderTableBody.appendChild(row);
    });
}

async function deleteFromOrder(id) {
    await fetch(API_BESTELLUNG + "/" + id, { method: "DELETE" });
    loadOrder();
}

async function loadFoodList() {
    try {
        const response = await fetch(API);
        const gerichte = await response.json();

        foodTableBody.innerHTML = "";

        gerichte.forEach((gericht, index) => {
            const reihe = document.createElement("tr");

            reihe.innerHTML = `
                <td>${index + 1}</td>
                <td>${gericht.name}</td>
                <td>${gericht.preis}€</td>
                <td>${gericht.vegetarisch ? "Ja" : "Nein"}</td>
                <td>
                    <button type="button" onclick="addToOrder(${gericht.id})">Add to Order</button>
                    <button type="button" onclick="openDelete(${gericht.id})">Delete</button>
                </td>
            `;

            foodTableBody.appendChild(reihe);
        });
        loadOrder();
    } catch (error) {
        console.error("Fehler:", error);
    }
}
loadFoodList();
