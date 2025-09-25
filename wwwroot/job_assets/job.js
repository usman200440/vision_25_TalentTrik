let allCountries = [];

// Load countries via API
window.addEventListener("DOMContentLoaded", async () => {
    const countryDropdown = document.getElementById("locationCountry");
    countryDropdown.innerHTML = '<option selected disabled>Select country...</option>';
    try {
        const res = await fetch('https://countriesnow.space/api/v0.1/countries');
        const data = await res.json();
        allCountries = data.data;

        allCountries.forEach(c => {
            const option = document.createElement("option");
            option.value = c.country;
            option.textContent = c.country;
            countryDropdown.appendChild(option);
        });
    } catch {

    }
});

// When country is selected
function loadCities() {
    const selected = document.getElementById("locationCountry").value;
    const cityDropdown = document.getElementById("city");
    cityDropdown.innerHTML = '<option selected disabled>Loading cities...</option>';

    if (selected === "Pakistan") {
        const pakCities = [
            "Karachi", "Lahore", "Faisalabad", "Rawalpindi",
            "Gujranwala", "Multan", "Hyderabad", "Peshawar",
            "Quetta", "Islamabad"
        ];
        cityDropdown.innerHTML = '<option selected disabled>Select a city...</option>';
        pakCities.forEach(city => {
            const opt = document.createElement("option");
            opt.value = city;
            opt.textContent = city;
            cityDropdown.appendChild(opt);
        });
    } else {
        const countryObj = allCountries.find(c => c.country === selected);
        if (countryObj && countryObj.cities.length) {
            cityDropdown.innerHTML = '<option selected disabled>Select a city...</option>';
            countryObj.cities.forEach(city => {
                const opt = document.createElement("option");
                opt.value = city;
                opt.textContent = city;
                cityDropdown.appendChild(opt);
            });
        } else {
            cityDropdown.innerHTML = '<option selected disabled>No cities found</option>';
        }
    }
}

// Logo preview logic
