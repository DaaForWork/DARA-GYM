
document.getElementById("signupForm").addEventListener("submit", function(event) {
    event.preventDefault();

    let fullName = document.getElementById("fullName").value.trim();
    let email = document.getElementById("email").value.trim();
    let password = document.getElementById("password").value;
    let confirmPassword = document.getElementById("confirmPassword").value;
    let membership = document.getElementById("membership").value;
    let message = document.getElementById("signupMessage");

    if (fullName.length < 3) {
    message.textContent = "Please enter a valid full name.";
    message.style.color = "#ff6b6b";
    return;
    }

    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
    message.textContent = "Please enter a valid email address.";
    message.style.color = "#ff6b6b";
    return;
    }

    if (password.length < 8) {
    message.textContent = "Password must be at least 8 characters.";
    message.style.color = "#ff6b6b";
    return;
    }

    if (!/[0-9]/.test(password)) {
    message.textContent = "Password must contain at least one number.";
    message.style.color = "#ff6b6b";
    return;
    }

    if (membership === "") {
    message.textContent = "Please select a membership plan.";
    message.style.color = "#ff6b6b";
    return;
    }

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
