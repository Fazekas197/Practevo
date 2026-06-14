<script setup lang="ts">
	import { onMounted } from "vue";
	import { motion } from "motion-v";
	import { useAiStore } from "~/stores/useAiStore";

	const aiStore = useAiStore();
	const route = useRoute();
	const router = useRouter();

	const deleteModalOpen = ref(false);
	const pendingDeleteId = ref<number | null>(null);

	onMounted(() => {
		// Only fetch once — subsequent updates come from optimistic local mutations
		if (!aiStore.hasFetched) {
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

	const confirmDelete = (id: number) => {
		pendingDeleteId.value = id;
		deleteModalOpen.value = true;
	};

	const handleDelete = async () => {
		if (!pendingDeleteId.value) return;
		const id = pendingDeleteId.value;

		deleteModalOpen.value = false;
		pendingDeleteId.value = null;

		if (route.params.id && Number(route.params.id) === id) {
			router.push("/ai");
		}
		await aiStore.deleteSession(id);
	};
</script>

<template>
	<div class="flex flex-col h-full py-6 w-full lg:w-64 xl:w-68 2xl:w-94">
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
			<template v-if="aiStore.loading">
				<div class="p-4 space-y-2" v-for="i in 5" :key="i">
					<USkeleton class="h-4 w-3/4" />
					<USkeleton class="h-3 w-1/4" />
				</div>
			</template>
			<template v-else>
				<motion.div
					v-for="(conv, index) in aiStore.sessions"
					:key="conv.id"
					:initial="{ opacity: 0, x: 10 }"
					:animate="{ opacity: 1, x: 0 }"
					:transition="{ duration: 0.25, delay: index * 0.05 }"
				>
					<NuxtLink
						:to="`/ai/${conv.id}`"
						active-class="bg-bg-tertiary/50 ring-1 ring-primary/20"
						class="group flex flex-col gap-1 w-full p-4 rounded-xl transition-colors hover:bg-bg-tertiary/50 cursor-pointer"
					>
					<div class="flex items-center justify-between space-x-4">
						<p
							class="text-sm font-semibold text-text truncate leading-tight flex-1 min-w-0"
						>
							{{ conv.title || "New Chat" }}
						</p>
						<div
							class="relative flex items-center justify-end space-x-2 lg:space-x-0 lg:w-16 h-6 shrink-0"
						>
							<span
								class="text-xs text-text-grey tabular-nums transition-all duration-200 lg:absolute lg:right-0 lg:group-hover:opacity-0 lg:group-hover:scale-95"
							>
								{{ formatDate(conv.createdAt) }}
							</span>
							<UButton
								color="error"
								variant="ghost"
								size="xs"
								class="cursor-pointer transition-all duration-200 lg:absolute lg:right-0 lg:opacity-0 lg:scale-90 lg:group-hover:opacity-100 lg:group-hover:scale-100"
								icon="i-lucide-trash-2"
								@click.stop.prevent="confirmDelete(conv.id)"
							/>
						</div>
					</div>
					</NuxtLink>
				</motion.div>
			</template>
		</div>

		<UButton
			to="/ai"
			variant="soft"
			class="justify-center"
			icon="i-lucide-plus"
		>
			New Chat
		</UButton>

		<!-- Delete confirmation modal -->
		<UModal
			v-model:open="deleteModalOpen"
			close-icon="i-lucide-x"
			title="Delete conversation"
		>
			<template #body>
				<div class="text-center">
					<h2>
						Are you sure you want to delete this conversation?
					</h2>
					<h3 class="text-text-grey">
						This action can't be undone.
					</h3>
				</div>
				<div class="flex items-center gap-4 mt-8">
					<UButton
						label="Cancel"
						@click="deleteModalOpen = false"
					/>
					<UButton
						label="Delete"
						color="error"
						@click="handleDelete"
					/>
				</div>
			</template>
		</UModal>
	</div>
</template>
