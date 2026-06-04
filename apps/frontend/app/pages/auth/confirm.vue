<script setup lang="ts">
	const user = useSupabaseUser();

	// Get redirect path from cookies
	const cookieName = useRuntimeConfig().public.supabase.cookieName;
	const redirectPath = useCookie(`${cookieName}-redirect-path`).value;

	watch(
		user,
		() => {
			if (user.value) {
				// Clear cookie
				useCookie(`${cookieName}-redirect-path`).value = null;
				// Redirect to path
				return navigateTo(redirectPath || "/auth/onboarding");
			}
		},
		{ immediate: true },
	);

	useSeoMeta({
		title: 'Confirming Your Account | Practevo',
		description: 'Please wait while we verify your email and complete your sign-in.',
		robots: 'noindex, nofollow',
		ogTitle: 'Confirming Your Account | Practevo',
		ogDescription: 'Please wait while we verify your email and complete your sign-in.',
		ogType: 'website',
		ogSiteName: 'Practevo',
		twitterCard: 'summary',
	});
</script>

<template>
	<div class="flex items-center justify-center h-screen w-full">
		<div class="flex flex-col items-center gap-4">
			<p class="text-text-grey font-medium text-lg">
				Waiting for login...
			</p>
		</div>
	</div>
</template>
