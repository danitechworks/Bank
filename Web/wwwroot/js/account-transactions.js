const loadMoreButton = document.getElementById("load-more");
const transactionRows = document.getElementById("transaction-rows");
const errorMessage = document.getElementById("transaction-error");

if (loadMoreButton) {
    loadMoreButton.addEventListener("click", async () => {
        loadMoreButton.disabled = true;
        errorMessage.textContent = "";

        try {
            const page = Number(loadMoreButton.dataset.nextPage);
            const url = new URL(loadMoreButton.dataset.url, window.location.origin);
            url.searchParams.set("page", page);

            const response = await fetch(url, {
                headers: { Accept: "application/json" }
            });

            if (!response.ok) {
                throw new Error("Could not load transactions.");
            }

            const data = await response.json();

            for (const transaction of data.transactions) {
                const row = document.createElement("tr");

                const values = [
                    transaction.date,
                    transaction.type,
                    transaction.operation,
                    Number(transaction.amount).toLocaleString(undefined, {
                        minimumFractionDigits: 2,
                        maximumFractionDigits: 2
                    }),
                    Number(transaction.balance).toLocaleString(undefined, {
                        minimumFractionDigits: 2,
                        maximumFractionDigits: 2
                    })
                ];

                for (const value of values) {
                    const cell = document.createElement("td");
                    cell.textContent = value;
                    row.appendChild(cell);
                }

                transactionRows.appendChild(row);
            }

            loadMoreButton.dataset.nextPage = page + 1;
            loadMoreButton.hidden = !data.hasMore;
        } catch (error) {
            errorMessage.textContent =
                "Could not load more transactions. Please try again.";
        } finally {
            loadMoreButton.disabled = false;
        }
    });
}