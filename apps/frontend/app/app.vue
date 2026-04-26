<script setup lang="ts">
	const metadataStore = useMetadataStore();
	await callOnce(metadataStore.fetchMetadata);
</script>

<template>
	<UApp>
		<NuxtLayout>
			<NuxtPage />
		</NuxtLayout>
	</UApp>
</template>
