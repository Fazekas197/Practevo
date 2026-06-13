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
	const userStore = useUserStore();

	await callOnce(metadataStore.fetchMetadata);

	const { $pwa } = useNuxtApp();
</script>

<template>
	<UApp :locale="locale">
		<VitePwaManifest />
		<NuxtLayout>
			<NuxtPage />
		</NuxtLayout>

		<!-- PWA install banner — zero extra files -->
		<Teleport to="body">
			<div
				v-if="$pwa?.showInstallPrompt && !$pwa?.isPWAInstalled"
				class="fixed bottom-4 left-4 right-4 z-50 flex items-center justify-between rounded-xl bg-[#1e1e1e] px-4 py-3 shadow-lg"
			>
				<div class="flex items-center gap-3">
					<img
						src="/icon-192.png"
						class="h-10 w-10 rounded-lg"
						alt="Practevo"
					/>
					<div>
						<p class="text-sm font-semibold text-white">Practevo</p>
						<p class="text-xs text-gray-400">
							Install Practevo on your device
						</p>
					</div>
				</div>
				<div class="flex gap-2">
					<UButton
						variant="ghost"
						size="sm"
						@click="$pwa?.cancelInstall()"
						>Not now</UButton
					>
					<UButton size="sm" @click="$pwa?.install()"
						>Install</UButton
					>
				</div>
			</div>
		</Teleport>
	</UApp>
</template>
