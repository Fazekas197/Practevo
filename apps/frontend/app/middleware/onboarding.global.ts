export default defineNuxtRouteMiddleware(async (to) => {
	const userStore = useUserStore();
	const authUser = useSupabaseUser();

	// If the user is not authenticated, let the existing auth flow handle it
	if (!authUser.value) {
		return;
	}

	// Wait for the profile to load if it hasn't already
	if (!userStore.user) {
		await userStore.fetchUser();
	}

	// If the profile loaded successfully
	if (userStore.user) {
		// 1. If not onboarded and trying to access any page OTHER than onboarding
		if (!userStore.user.onboarded && to.path !== "/auth/onboarding") {
			return navigateTo("/auth/onboarding");
		}

		// 2. If already onboarded and trying to access the onboarding page
		if (userStore.user.onboarded && to.path === "/auth/onboarding") {
			return navigateTo("/");
		}
	}
});
