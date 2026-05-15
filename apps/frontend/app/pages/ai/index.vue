<script setup lang="ts">
	const testMessages = [
		{
			role: "user" as const,
			message:
				"Fa un exercitiu care te invata sa faci hammer on in contextul slap bass. Ceea ce fac este: slap pe fret 3 coarda E si hammer on pe fret 5, iar apoi cobor pe fiecare coarda si apoi urc. Apoi merg de pe fret 5 slap pe fret 7 hammer on si la fel cobor si urc",
		},
		{
			role: "assistant" as const,
			message: `## Exercițiu: The 2-Bar Gap Challenge

### **Description**

Acesta este nivelul următor al "detectorului de minciuni". Dacă la o singură măsură de liniște poți uneori să "ghicești" intrarea, la două măsuri (8 timpi) de tăcere orice mică eroare de tempo se amplifică. Acest exercițiu te forțează să internalizezi nu doar pulsul scurt (bătaia), ci și structura frazării muzicale. Este testul suprem pentru a vedea dacă poți menține un groove solid pe durate mai lungi fără "cârje ajutătoare".

**How to do it**

1. Setarea: Configurează metronomul să bată 8 timpi (2 măsuri), apoi să tacă 8 timpi (2 măsuri).
   - Ciclul: Sunet (2 măsuri) → Liniște (2 măsuri) → Repetă.
2. Alege Materialul:
   - Fraze de 4 măsuri: Alege un riff sau o progresie de acorduri care durează 4 măsuri. Vei cânta prima jumătate cu metronomul și a doua jumătate "în orb".
   - Groove continuu: Cântă un ritm simplu și încearcă să nu fluctuezi deloc intensitatea când dispare click-ul.
3. Obiectivul: Când metronomul reintră după cele două măsuri lungi de tăcere, trebuie să fii perfect pe "Unu". Senzația trebuie să fie ca și cum metronomul s-a luat după tine, nu invers.`,
		},
	];
</script>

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

		<div class="flex-1 overflow-y-auto space-y-4 py-4">
			<AIChatBubble
				v-for="(msg, i) in testMessages"
				:key="i"
				:message="msg.message"
				:role="msg.role"
			/>
		</div>

		<div class="shrink-0 py-4">
			<UChatPrompt
				variant="soft"
				:maxrows="4"
				autoresize
				:ui="{
					root: 'bg-bg-secondary',
					body: 'items-center bg-bg-secondary',
				}"
			>
				<UChatPromptSubmit class="rounded-full p-2 lg:p-2 w-fit!" />
			</UChatPrompt>
		</div>

		<!-- Desktop-only: fixed History sidebar -->
		<aside
			class="hidden lg:flex flex-col px-6 py-4 shrink-0 bg-bg-black fixed right-0 top-0 h-dvh z-10"
		>
			<AIHistorySidebar />
		</aside>
	</div>
</template>
