// Pull-to-refresh para RefreshContainer
function initPullToRefresh(container, dotNetRef) {
    let startY = 0;
    let isDragging = false;
    let containerEl = container;

    // Touch events
    containerEl.addEventListener('touchstart', (e) => {
        if (containerEl.scrollTop === 0) {
            startY = e.touches[0].clientY;
            isDragging = true;
            dotNetRef.invokeMethodAsync('OnTouchStart', startY);
        }
    }, { passive: true });

    containerEl.addEventListener('touchmove', (e) => {
        if (!isDragging) return;
        const currentY = e.touches[0].clientY;
        const distance = currentY - startY;
        if (distance > 0) {
            e.preventDefault(); // Evitar scroll nativo mientras arrastramos
            dotNetRef.invokeMethodAsync('OnTouchMove', currentY);
        } else {
            isDragging = false;
            dotNetRef.invokeMethodAsync('OnTouchEnd');
        }
    }, { passive: false });

    containerEl.addEventListener('touchend', () => {
        if (isDragging) {
            isDragging = false;
            dotNetRef.invokeMethodAsync('OnTouchEnd');
        }
    }, { passive: true });

    // Mouse events (para testing en desktop)
    containerEl.addEventListener('mousedown', (e) => {
        if (containerEl.scrollTop === 0) {
            startY = e.clientY;
            isDragging = true;
            dotNetRef.invokeMethodAsync('OnTouchStart', startY);
        }
    });

    window.addEventListener('mousemove', (e) => {
        if (!isDragging) return;
        const distance = e.clientY - startY;
        if (distance > 0) {
            e.preventDefault();
            dotNetRef.invokeMethodAsync('OnTouchMove', e.clientY);
        } else {
            isDragging = false;
            dotNetRef.invokeMethodAsync('OnTouchEnd');
        }
    });

    window.addEventListener('mouseup', () => {
        if (isDragging) {
            isDragging = false;
            dotNetRef.invokeMethodAsync('OnTouchEnd');
        }
    });
}

// Animar retorno suave cuando no se alcanza el threshold
function animatePullRelease(container) {
    const indicator = container.querySelector('.refresh-indicator');
    if (indicator) {
        indicator.style.transition = 'transform 0.3s cubic-bezier(0.4, 0, 0.2, 1)';
        indicator.style.transform = 'translateY(-80px)'; // -Threshold
        setTimeout(() => {
            indicator.style.transform = 'translateY(-80px)';
        }, 50);
    }
}
window.reporterosScrollCarousel = (element, amount) => element?.scrollBy({ left: amount, behavior: 'smooth' });
