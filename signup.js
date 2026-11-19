
document.getElementById("signupForm").addEventListener("submit", function(event) {
    event.preventDefault();

    let fullName = document.getElementById("fullName").value.trim();
    let email = document.getElementById("email").value.trim();
    let password = document.getElementById("password").value;
    let confirmPassword = document.getElementById("confirmPassword").value;
    let membership = document.getElementById("membership").value;
    let message = document.getElementById("signupMessage");

    if (password !== confirmPassword) {
        message.textContent = "Passwords do not match!";
        message.style.color = "#ff6b6b";
        return;
    }

    localStorage.setItem("daraName", fullName);
    localStorage.setItem("daraEmail", email);
    localStorage.setItem("daraPassword", password);
    localStorage.setItem("daraMembership", membership);

    message.textContent = "Account created successfully! You can now log in.";
    message.style.color = "#a3e635";

    document.getElementById("signupForm").reset();
});
