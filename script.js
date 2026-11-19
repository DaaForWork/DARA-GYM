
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
