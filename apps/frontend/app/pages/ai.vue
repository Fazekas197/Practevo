<script setup lang="ts"></script>

<template>
	<div
		class="lg:pr-76 xl:pr-84 2xl:pr-96 flex flex-col h-[calc(100dvh-11.5rem)] lg:h-[calc(100dvh-6rem)]"
	>
		<div
			class="space-y-7 lg:space-y-10 flex items-baseline justify-between shrink-0"
		>
			<PageHeader title="AI Assistant" description="" />

			<USlideover
				side="right"
				class="lg:hidden"
				:overlay="false"
				title="Recent Discussions"
				:ui="{ title: 'text-white', header: 'px-8!' }"
			>
				<UButton
					icon="i-lucide-history"
					variant="ghost"
					size="xl"
					class="w-fit rounded-xl text-white"
				/>
				<template #body>
					<AIHistorySidebar />
				</template>
			</USlideover>
		</div>

		<!-- Child pages (index.vue or [id].vue) will render here -->
		<NuxtPage />

		<!-- Desktop-only: fixed History sidebar -->
		<aside
			class="hidden lg:flex flex-col px-6 py-4 shrink-0 bg-bg-black fixed right-0 top-0 h-dvh z-10"
		>
			<AIHistorySidebar />
		</aside>
	</div>
</template>
