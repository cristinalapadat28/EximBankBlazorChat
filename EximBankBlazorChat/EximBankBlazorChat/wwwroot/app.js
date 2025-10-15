window.toggleChatTheme = () => {
    const chatWindow = document.querySelector('.chat-window');
    if (!chatWindow) return;

    if (chatWindow.classList.contains('dark')) {
        chatWindow.classList.remove('dark');
        localStorage.setItem('chatTheme', 'light');
    } else {
        chatWindow.classList.add('dark');
        localStorage.setItem('chatTheme', 'dark');
    }
};

window.applySavedTheme = () => {
    const theme = localStorage.getItem('chatTheme');
    const chatWindow = document.querySelector('.chat-window');
    if (theme === 'dark' && chatWindow) {
        chatWindow.classList.add('dark');
    }
};