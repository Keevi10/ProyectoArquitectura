const apiBaseUrl = "http://localhost:5014/api";
const productsContainer = document.getElementById("products");
const cartContainer = document.getElementById("cart");
const messageContainer = document.getElementById("message");
const tableNumberInput = document.getElementById("tableNumber");
const confirmOrderBtn = document.getElementById("confirmOrderBtn");

const cart = new Map();

async function fetchProducts() {
    const response = await fetch(`${apiBaseUrl}/products`);
    if (!response.ok) {
        throw new Error("No se pudo obtener el catálogo.");
    }
    return response.json();
}

function renderProducts(products) {
    productsContainer.innerHTML = "";
    products.forEach((product) => {
        const card = document.createElement("article");
        card.className = "product";
        card.innerHTML = `
            <h3>${product.name}</h3>
            <p>Precio: S/ ${Number(product.price).toFixed(2)}</p>
            <p>${product.isAvailable ? "Disponible" : "No disponible"}</p>
            <button ${!product.isAvailable ? "disabled" : ""}>Agregar</button>
        `;

        card.querySelector("button").addEventListener("click", () => {
            const current = cart.get(product.id) ?? { ...product, quantity: 0 };
            current.quantity += 1;
            cart.set(product.id, current);
            renderCart();
        });

        productsContainer.appendChild(card);
    });
}

function renderCart() {
    if (cart.size === 0) {
        cartContainer.textContent = "Carrito vacío.";
        return;
    }

    const items = Array.from(cart.values());
    const total = items.reduce((sum, item) => sum + Number(item.price) * item.quantity, 0);
    cartContainer.innerHTML = `
        <ul>
            ${items.map((item) => `<li>${item.name} x ${item.quantity}</li>`).join("")}
        </ul>
        <p>Total estimado: S/ ${total.toFixed(2)}</p>
    `;
}

async function confirmOrder() {
    if (cart.size === 0) {
        messageContainer.textContent = "Agrega al menos un producto.";
        return;
    }

    const payload = {
        tableNumber: Number(tableNumberInput.value),
        paymentConfirmed: true,
        items: Array.from(cart.values()).map((item) => ({
            productId: item.id,
            quantity: item.quantity
        }))
    };

    const response = await fetch(`${apiBaseUrl}/orders/confirm`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(payload)
    });

    if (!response.ok) {
        const errorText = await response.text();
        messageContainer.textContent = `Error al confirmar: ${errorText}`;
        return;
    }

    const result = await response.json();
    messageContainer.textContent = `Pedido ${result.orderId} confirmado. Estado: ${result.status}`;
    cart.clear();
    renderCart();
}

confirmOrderBtn.addEventListener("click", () => {
    confirmOrder().catch((error) => {
        messageContainer.textContent = error.message;
    });
});

fetchProducts()
    .then(renderProducts)
    .then(renderCart)
    .catch((error) => {
        messageContainer.textContent = error.message;
    });
