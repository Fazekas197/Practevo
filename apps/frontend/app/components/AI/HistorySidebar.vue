<script setup lang="ts">
	import { onMounted } from "vue";
	import { useAiStore } from "~/stores/useAiStore";

	const aiStore = useAiStore();

	onMounted(() => {
		// Only fetch once — subsequent updates come from optimistic local mutations
		if (aiStore.sessions.length === 0) {
			aiStore.fetchSessions();
		}
	});

	const formatDate = (dateStr: string) => {
		const d = new Date(dateStr);
		return d.toLocaleDateString(undefined, {
			month: "short",
			day: "numeric",
		});
	};
</script>

<template>
	<div class="flex flex-col h-full py-6">
		<!-- Header -->
		<div class="hidden lg:block px-5 pb-4">
			<p
				class="text-xs font-semibold tracking-widest uppercase text-text-grey"
			>
				Recent Discussions
			</p>
		</div>

		<!-- Conversation list -->
		<div class="flex-1 overflow-y-auto px-2 space-y-1">
			<div v-if="aiStore.loading" class="flex justify-center p-4">
				<UIcon
					name="i-lucide-loader-2"
					class="w-6 h-6 animate-spin text-text-grey"
				/>
			</div>
			<NuxtLink
				v-for="conv in aiStore.sessions"
				:key="conv.id"
				:to="`/ai/${conv.id}`"
				active-class="bg-bg-tertiary/50 ring-1 ring-primary/20"
				class="group flex flex-col gap-1 xl:w-68 2xl:w-94 p-4 rounded-xl transition-colors hover:bg-bg-tertiary/50 cursor-pointer"
			>
				<div class="flex items-center justify-between space-x-4">
					<p
						class="text-sm font-semibold text-text truncate leading-tight"
					>
						{{ conv.title || "New Chat" }}
					</p>
					<span class="text-xs text-text-grey shrink-0 tabular-nums">
						{{ formatDate(conv.createdAt) }}
					</span>
				</div>
			</NuxtLink>
		</div>

		<UButton
			to="/ai"
			variant="soft"
			class="mt-4 mx-4 justify-center"
			icon="i-lucide-plus"
		>
			New Chat
		</UButton>
	</div>
</template>
