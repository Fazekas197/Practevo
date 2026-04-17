export function useNavItems() {
	const items = [
		{ label: "Dashboard", icon: "i-lucide-layout-dashboard", to: "/" },
		{ label: "Study Plans", icon: "i-lucide-calendar-range", to: "/plans" },
		{ label: "Exercise DB", icon: "i-lucide-dumbbell", to: "/exercises" },
		{ label: "AI Assistant", icon: "i-lucide-bot", to: "/ai" },
	];

	return { items };
}
