
document.addEventListener("DOMContentLoaded", function () {
    const welcome = document.getElementById("welcomeMessage");

    if (welcome) {
        const hour = new Date().getHours();
        let greeting;

        if (hour < 12) {
            greeting = "Good morning";
        } else if (hour < 18) {
            greeting = "Good afternoon";
        } else {
            greeting = "Good evening";
        }

        welcome.textContent = greeting +
            "! Ready to start your fitness journey?";
    }
});

let currentImage = 0;

function changeGymImage() {
    const images = [
        "images/gym.jpg",
        "images/about.jpg"
    ];

    currentImage = (currentImage + 1) % images.length;

    document.getElementById("gymImage").src = images[currentImage];
}

function changeTextColor() {
    const welcome = document.getElementById("welcomeMessage");

    if (welcome.style.color === "orange") {
        welcome.style.color = "#a3e635";
    } else {
        welcome.style.color = "orange";
    }
}

function toggleGymInfo() {
    const info = document.getElementById("extraInfo");

    if (info.style.display === "none") {
        info.style.display = "block";
    } else {
        info.style.display = "none";
    }
}
