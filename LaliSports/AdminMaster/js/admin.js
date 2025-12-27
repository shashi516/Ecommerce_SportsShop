// Sidebar toggle
const sidebar = document.getElementById("sidebar");
const content = document.getElementById("content");
const toggleBtn = document.getElementById("toggleBtn");

toggleBtn.addEventListener("click", () => {
    sidebar.classList.toggle("close");
    content.classList.toggle("slide");
});

// Submenu dropdown toggle
const dropdownLinks = document.querySelectorAll(".dropdown-toggle");

dropdownLinks.forEach(link => {
    link.addEventListener("click", (e) => {
        e.preventDefault();
        const parent = link.parentElement;

       
        document.querySelectorAll(".dropdown").forEach(item => {
            if (item !== parent) item.classList.remove("open");
        });

        parent.classList.toggle("open");
    });
});
