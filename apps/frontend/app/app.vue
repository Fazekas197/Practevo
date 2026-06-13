<script setup lang="ts">
	import { en } from "@nuxt/ui/locale";

	const locale = extendLocale(en, {
		code: "en-GB",
		messages: {
			commandPalette: {
				placeholder: "Search a component...",
			},
		},
	});

	const metadataStore = useMetadataStore();
	const userStore = useUserStore(); // Initializes the store and starts watching the authUser

	await callOnce(metadataStore.fetchMetadata);
</script>

<template>
	<UApp :locale="locale">
		<VitePwaManifest />
		<NuxtLayout>
			<NuxtPage />
		</NuxtLayout>
	</UApp>
</template>
