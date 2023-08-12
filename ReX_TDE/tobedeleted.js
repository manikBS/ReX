async function fetchData() {
  var a = [];
  return Promise.resolve(a);
}

async function main() {
  try {
    const resultArray = await fetchData();
    console.log("Data Array:", resultArray);
  } catch (error) {
    console.error("An error occurred:", error);
  }
}

main();
