<template>
	<UDashboardGroup class="flex h-screen bg-bg">
		<!-- Desktop: Sidebar -->
		<AppSidebar />

		<!-- Main content area -->
		<UDashboardPanel
			class="flex-1 flex flex-col min-w-0 h-screen overflow-y-auto"
		>
			<!-- Mobile: Top header -->
			<AppMobileHeader />

			<!-- Page content -->
			<main class="flex-1 p-4 pt-20 pb-26 lg:p-12">
				<slot />
			</main>

			<!-- Mobile: Bottom nav -->
			<AppBottomNav />
		</UDashboardPanel>
	</UDashboardGroup>
</template>
