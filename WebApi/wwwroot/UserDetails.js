function revealUpdating() {
    const updating = document.getElementById("updating");
    updating.style.display = "flex";
}
const user = JSON.parse(localStorage.getItem("user"));
const theName = document.querySelector("#theName")
const userEmail = document.querySelector("#newUserName");
const pass = document.querySelector("#newPassword");
const firstName = document.querySelector("#firstName");
const lastName = document.querySelector("#lastName");
const message = document.querySelector("#er2");

// Nobody is logged in (the page was opened directly or the storage was cleared), so send them to log in.
// replace() keeps this page out of the history, so Back does not return to it.
if (!user)
    window.location.replace("Home.html");
else
    showUserDetails();

function showUserDetails() {
    theName.textContent = user.firstName;
    userEmail.value = user.email;
    firstName.value = user.firstName;
    lastName.value = user.lastName;
}



async function checkPassword() {
    const password = document.querySelector("#newPassword").value
    if (!password)
        return;
    message.textContent = "";
    let response;
    try {
        response = await fetch("/api/password", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(password)
        });
    }
    catch {
        message.textContent = "לא ניתן להתחבר לשרת. בדוק את החיבור ונסה שוב.";
        return;
    }
    if (!response.ok) {
        console.error("Password check failed");
        return
    }
    const passwordProgress = document.querySelector("#prog")
    passwordProgress.value = await response.json()
    passwordProgress.style.display = "flex"
}


async function updateUser() {

    if (!userEmail.value || !pass.value || !lastName.value || !firstName.value) {
        message.textContent = "אנא מלא את כל השדות";
        return;
    }
    const newUserDetailes = {
        UserID: user.id,
        Email: userEmail.value,
        Password: pass.value,
        FirstName: firstName.value,
        LastName: lastName.value,
    }
    try {
        const requestPass = "/api/users/" + newUserDetailes.UserID.toString();
        const responseOurPost = await fetch(requestPass, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(newUserDetailes)
        });
        if (!responseOurPost.ok) {
            if (responseOurPost.status === 400)
                message.textContent = "העדכון נכשל. נסה כתובת אימייל אחרת, או חזק את הסיסמה."
            else message.textContent = "אירעה שגיאה במהלך העידכון";
            return;
        }
        message.textContent = "העדכון בוצע בהצלחה";
        const updatedUser = {
            id: user.id,
            email: userEmail.value,
            firstName: firstName.value,
            lastName: lastName.value,
        }
        localStorage.setItem("user", JSON.stringify(updatedUser))
        theName.textContent = updatedUser.firstName;
    }
    catch {
        message.textContent = "לא ניתן להתחבר לשרת. בדוק את החיבור ונסה שוב.";
    }
}
