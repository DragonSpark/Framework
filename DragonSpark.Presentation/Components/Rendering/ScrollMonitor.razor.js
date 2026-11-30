const positions = new Map();
let activeUrl = window.location.href;
let isPopstate = false;
let isRestoring = false;
let pendingRestoreUrl = null;
let pendingRestoreY = null;
let pendingEnhancedTimer = null;
let restoreToken = 0;
let rafScheduled = false;
let desiredScrollY = null;
let userHasScrolled = true;
let restoreFinishedAt = 0;
let activeResizeObserver = null;
let activeSettleTimer = null;

if ('scrollRestoration' in history) {
	history.scrollRestoration = 'manual';
}

function maxScrollY() {
	const h = document.documentElement ? document.documentElement.scrollHeight : 0;
	return Math.max(0, h - window.innerHeight);
}

function clearRestoreWatchers() {
	if (activeResizeObserver) {
		activeResizeObserver.disconnect();
		activeResizeObserver = null;
	}
	if (activeSettleTimer !== null) {
		clearTimeout(activeSettleTimer);
		activeSettleTimer = null;
	}
	if (pendingEnhancedTimer !== null) {
		clearTimeout(pendingEnhancedTimer);
		pendingEnhancedTimer = null;
	}
	pendingRestoreUrl = null;
	pendingRestoreY = null;
	desiredScrollY = null;
	rafScheduled = false;
}

function canSaveScroll() {
	if (isRestoring) return false;
	if (userHasScrolled) return true;
	return (performance.now() - restoreFinishedAt) >= 250;
}

function save(url, y, reason) {
	if (!url) return;
	if (reason === 'scroll' && !canSaveScroll()) return;
	positions.set(url, Math.max(0, Math.round(y)));
}

function scheduleScrollTo(targetY) {
	desiredScrollY = Math.max(0, Math.round(targetY));
	if (rafScheduled) return;
	rafScheduled = true;

	requestAnimationFrame(() => {
		rafScheduled = false;
		if (!isRestoring || desiredScrollY === null) return;
		const goal = desiredScrollY;
		if (Math.abs(Math.round(window.scrollY) - goal) > 1) {
			window.scrollTo(0, goal);
		}
	});
}

function beginRestore(url, targetY) {
	clearRestoreWatchers();
	const token = ++restoreToken;
	const goal = Math.max(0, Math.round(targetY));
	isRestoring = true;
	userHasScrolled = false;

	if (Math.abs(Math.round(window.scrollY) - goal) > 1) {
		window.scrollTo(0, goal);
	}

	scheduleScrollTo(goal);

	if (typeof ResizeObserver !== 'undefined' && document.documentElement) {
		activeResizeObserver = new ResizeObserver(() => {
			if (token !== restoreToken || !isRestoring) return;
			if (Math.abs(Math.round(window.scrollY) - goal) > 1 && maxScrollY() >= goal) {
				scheduleScrollTo(goal);
			}
		});
		activeResizeObserver.observe(document.documentElement);
	}

	activeSettleTimer = setTimeout(() => {
		if (token !== restoreToken) return;
		if (Math.abs(Math.round(window.scrollY) - goal) > 1) {
			window.scrollTo(0, goal);
		}
		isRestoring = false;
		restoreFinishedAt = performance.now();
		clearRestoreWatchers();
	}, 220);
}

function onUrlChange(source) {
	const nextUrl = window.location.href;
	const fromPop = isPopstate;
	isPopstate = false;

	if (source === 'enhancedload' && pendingRestoreUrl && nextUrl === pendingRestoreUrl) {
		const urlToRestore = pendingRestoreUrl;
		const yToRestore = pendingRestoreY;
		beginRestore(urlToRestore, yToRestore);
		return;
	}

	if (nextUrl === activeUrl) return;

	if (!fromPop && !isRestoring) {
		save(activeUrl, window.scrollY, `before-${source}`);
	}

	activeUrl = nextUrl;
	const storedY = positions.get(nextUrl);

	if (fromPop && typeof storedY === 'number') {
		clearRestoreWatchers();
		pendingRestoreUrl = nextUrl;
		pendingRestoreY = storedY;
		isRestoring = true;
		userHasScrolled = false;

		pendingEnhancedTimer = setTimeout(() => {
			if (!pendingRestoreUrl || pendingRestoreUrl !== nextUrl) return;
			const u = pendingRestoreUrl;
			const y = pendingRestoreY;
			beginRestore(u, y);
		}, 60);
	} else {
		clearRestoreWatchers();
		isRestoring = false;
		userHasScrolled = false;
		window.scrollTo(0, 0);
	}
}

function markUserIntent() {
	userHasScrolled = true;
}

window.addEventListener('wheel', markUserIntent, { passive: true });
window.addEventListener('pointerdown', markUserIntent, { passive: true });
window.addEventListener('touchstart', markUserIntent, { passive: true });
window.addEventListener('keydown', (e) => {
	if (e.key === 'ArrowDown' || e.key === 'ArrowUp' || e.key === 'PageDown' || e.key === 'PageUp' || e.key === 'Home' || e.key === 'End' || e.key === ' ') {
		markUserIntent();
	}
}, { passive: true });

window.addEventListener('scroll', () => save(window.location.href, window.scrollY, 'scroll'), { passive: true });
window.addEventListener('popstate', () => {
	isPopstate = true;
	onUrlChange('popstate');
});
document.addEventListener('enhancedload', () => {
	onUrlChange('enhancedload');
});