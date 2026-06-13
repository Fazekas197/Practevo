<script setup lang="ts">
	const { items } = useNavItems();
	const supabase = useSupabaseClient();

	const userStore = useUserStore();

	async function handleLogout() {
		await supabase.auth.signOut();
		navigateTo("/auth");
	}
</script>

<template>
	<UDashboardSidebar
		class="hidden lg:flex sticky top-0 h-dvh bg-bg-secondary border-r border-bg-tertiary min-w-1/5 2xl:min-w-16"
	>
		<template #header>
			<p class="text-2xl 2lx:text-3xl font-bold text-text leading-tight">
				Practevo
			</p>
		</template>

		<template #default>
			<UNavigationMenu
				:items="items"
				orientation="vertical"
				:ui="{
					link: 'group before:bg-transparent hover:before:bg-bg-tertiary/50 rounded-lg gap-x-3 px-4 py-3 font-bold text-base text-text-grey hover:text-text aria-[current=page]:text-secondary aria-[current=page]:bg-bg-tertiary my-3',
					linkLeadingIcon:
						'text-text-grey size-5.5 group-aria-[current=page]:text-secondary',
				}"
			/>
		</template>

		<template #footer>
			<UPopover>
				<div
					class="flex items-center gap-x-3 p-3 rounded-2xl my-6 w-full bg-bg-tertiary/30"
				>
					<UAvatar
						icon="i-lucide-user"
						class="bg-bg-tertiary"
						size="xl"
					/>
					<div class="flex-1 min-w-0">
						<p class="text-base font-bold text-text truncate">
							{{ userStore.user?.first_name }}
							{{ userStore.user?.last_name }}
						</p>
					</div>
					<UIcon
						name="i-lucide-settings"
						class="size-5 text-text-grey hover:text-text cursor-pointer transition-colors"
					/>
				</div>

				<template #content>
					<div class="p-1 w-full min-w-48">
						<UButton
							variant="ghost"
							icon="i-lucide-info"
							label="More info"
							class="w-full justify-start text-white"
							@click="navigateTo('/welcome')"
						/>
						<UButton
							color="error"
							variant="ghost"
							icon="i-lucide-log-out"
							label="Log out"
							class="w-full justify-start"
							@click="handleLogout"
						/>
					</div>
				</template>
			</UPopover>
		</template>
	</UDashboardSidebar>
</template>
