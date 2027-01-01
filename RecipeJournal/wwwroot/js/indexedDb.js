const databaseName = "RecipeJournalDB";
const databaseVersion = 1;

let databasePromise;

function openDatabase() {

  if (!databasePromise) {

    databasePromise = new Promise((resolve, reject) => {

      const request = indexedDB.open(
        databaseName,
        databaseVersion
      );

      request.onupgradeneeded = function () {

        const db = request.result;

        // Categories
        if (!db.objectStoreNames.contains("categories")) {

          db.createObjectStore("categories", {
            keyPath: "id"
          });
        }

        // Recipes
        if (!db.objectStoreNames.contains("recipes")) {

          const store = db.createObjectStore("recipes", {
            keyPath: "id"
          });

          store.createIndex("categoryId", "categoryId");
        }

        // Recipe entries
        if (!db.objectStoreNames.contains("recipeEntries")) {

          const store = db.createObjectStore("recipeEntries", {
            keyPath: "id"
          });

          store.createIndex("recipeId", "recipeId");
        }
      };

      request.onsuccess = () => resolve(request.result);

      request.onerror = () => reject(request.error);

    }).catch(error => {

      databasePromise = undefined;

      throw error;
    });
  }

  return databasePromise;
}

async function execute(storeName, mode, action) {

  const db = await openDatabase();

  return new Promise((resolve, reject) => {

    const transaction = db.transaction(storeName, mode);

    const store = transaction.objectStore(storeName);

    const request = action(store);

    transaction.oncomplete = () =>
      resolve(request.result ?? null);

    transaction.onerror = () =>
      reject(transaction.error ?? new Error("Database error."));

    transaction.onabort = () =>
      reject(transaction.error ?? new Error("Transaction aborted."));
  });
}

window.recipeDb = {

  getAll: (storeName) =>
    execute(storeName, "readonly",
      store => store.getAll()),

  getById: (storeName, id) =>
    execute(storeName, "readonly",
      store => store.get(id)),

  getByIndex: (storeName, indexName, value) =>
    execute(storeName, "readonly",
      store => store.index(indexName).getAll(value)),

  add: (storeName, item) =>
    execute(storeName, "readwrite",
      store => store.add(item)),

  update: (storeName, item) =>
    execute(storeName, "readwrite",
      store => store.put(item)),

  delete: (storeName, id) =>
    execute(storeName, "readwrite",
      store => store.delete(id))
};
