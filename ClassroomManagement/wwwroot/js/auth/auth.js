// Authentication related JavaScript functions

// Auto redirect functionality for email confirmation
function setupAutoRedirect(redirectUrl, delay = 5000) {
    if (redirectUrl) {
        setTimeout(function() {
            window.location.href = redirectUrl;
        }, delay);
    }
}

// Show countdown timer for auto redirect
function showCountdownTimer(redirectUrl, delay = 5000) {
    if (!redirectUrl) return;
    
    let timeLeft = Math.ceil(delay / 1000);
    const countdownElement = document.createElement('div');
    countdownElement.className = 'countdown-timer text-muted mt-2';
    countdownElement.innerHTML = `Tự động chuyển hướng sau <span class="countdown-number">${timeLeft}</span> giây...`;
    
    // Insert countdown after the main content
    const mainContent = document.querySelector('.confirm-email-card .card-body');
    if (mainContent) {
        mainContent.appendChild(countdownElement);
    }
    
    const countdownInterval = setInterval(function() {
        timeLeft--;
        const countdownNumber = document.querySelector('.countdown-number');
        if (countdownNumber) {
            countdownNumber.textContent = timeLeft;
        }
        
        if (timeLeft <= 0) {
            clearInterval(countdownInterval);
            window.location.href = redirectUrl;
        }
    }, 1000);
}

// Initialize when DOM is loaded
document.addEventListener('DOMContentLoaded', function() {
    // Check if this is the email confirmation result page
    const successMessage = document.querySelector('.alert-success');
    if (successMessage) {
        const loginUrl = document.querySelector('a[href*="Login"]')?.href;
        if (loginUrl) {
            showCountdownTimer(loginUrl, 5000);
        }
    }
});
