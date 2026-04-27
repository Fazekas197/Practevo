<script setup lang="ts">
	const metadataStore = useMetadataStore();
	const userStore = useUserStore(); // Initializes the store and starts watching the authUser

	await callOnce(metadataStore.fetchMetadata);
</script>

<template>
	<UApp>
		<NuxtLayout>
			<NuxtPage />
		</NuxtLayout>
	</UApp>
</template>
