
document.getElementById("loginForm").addEventListener("submit", function(event) {
    event.preventDefault();

    let email = document.getElementById("email").value;
    let password = document.getElementById("password").value;
    let message = document.getElementById("loginMessage");

    let savedEmail = localStorage.getItem("daraEmail");
    let savedPassword = localStorage.getItem("daraPassword");

    if (email === savedEmail && password === savedPassword && savedEmail !== null) {
        message.textContent = "Login successful! Welcome to DARA GYM.";
        message.style.color = "#a3e635";
    } else {
        message.textContent = "Incorrect email or password.";
        message.style.color = "#ff6b6b";
    }
});
