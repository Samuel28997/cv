// Vänta tills hela DOM:en har laddats innan koden körs
document.addEventListener('DOMContentLoaded', function () {
    // Hämta alla knappar som används för att öppna en modal (baserat på Bootstrap-attributet "data-bs-toggle")
    const deleteButtons = document.querySelectorAll('button[data-bs-toggle="modal"]');

    // Loopa igenom varje knapp
    deleteButtons.forEach(button => {
        // Lägg till en klickhändelse på varje knapp
        button.addEventListener('click', function () {
            // Hämta messageId från knappens "data-messageid"-attribut
            const messageId = button.getAttribute('data-messageid');

            // Hitta det dolda input-fältet i modalen med id "messageId"
            const messageIdInput = document.getElementById('messageId');

            // Om det dolda input-fältet finns, sätt dess värde till det hämtade messageId
            if (messageIdInput) {
                messageIdInput.value = messageId;
            }
        });
    });
});
