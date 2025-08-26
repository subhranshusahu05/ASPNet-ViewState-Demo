📌 ViewState Example in ASP.NET WebForms
📖 Overview

This project demonstrates the usage of ViewState in ASP.NET WebForms.
Since ASP.NET web applications are stateless by nature, ViewState helps in preserving values of controls across postbacks.

In this project, two examples are shown:

Button Click Counter – Maintains a hit count using ViewState.

User Input Storage – Stores and restores username and password using ViewState.

🛠️ Technologies Used

ASP.NET WebForms

C#

Visual Studio / .NET Framework

📂 Project Structure

WebForm1.aspx – UI design with TextBoxes, Buttons, and a Label.

WebForm1.aspx.cs – Code-behind with ViewState implementation.

🚀 Features

Hit Counter

Each time the button is clicked, the count increases.

Count is stored in ViewState["count"].

User Input Storage

On Submit, entered username & password are stored in ViewState.

TextBoxes are cleared after storing.

On Restore, saved values are retrieved from ViewState and shown again in TextBoxes.

📝 How It Works

ViewState stores values in a hidden field (__VIEWSTATE) in the page.

When the page posts back, ASP.NET reads this hidden field and restores the state.

Example:

if (ViewState["count"] == null)
{
    count = 1;
    ViewState["count"] = count;
}
else
{
    count = (int)ViewState["count"];
    count += 1;
    ViewState["count"] = count;
    lblcount.Text = "hit count:" + count;
}

📸 Screenshots

<img width="1920" height="972" alt="1" src="https://github.com/user-attachments/assets/ace9afc9-e3d3-4a6f-9108-7bb077d6a5fd" />
<img width="1920" height="972" alt="2" src="https://github.com/user-attachments/assets/ffaf5c54-6807-4c60-a82e-f7d0ad6719d0" />
<img width="1920" height="972" alt="3" src="https://github.com/user-attachments/assets/70407896-85d0-4a3c-b9ac-f5c0864322fb" />

📌 Learning Outcome
Learned how ASP.NET WebForms manage state using ViewState.
Understood how to preserve data between postbacks without using database/session.

⚠️ Disadvantages of ViewState
1.Security Risk – ViewState data is stored in the page itself, so anyone can see it in the page source. You can encrypt/decrypt it, but that needs extra coding. If security is important, it’s better to use server-side state management.
2.Performance Issues – Since ViewState is stored in the page, adding too much data makes the page heavier and slower.
3.Device Limitations – On low-memory devices (like some mobile phones), large ViewState data can cause issues.
4.Page-Specific – ViewState only works within the same page, it can’t be shared across pages.

✅ When to Use ViewState
1.When you only need to store small amounts of data.
2.When the data is not sensitive (avoid storing passwords or secure information).
