<script setup>
import { computed, onMounted, ref } from 'vue';
import { ubahnApi } from '../api/ubahnApi';
import LineCard from '../components/LineCard.vue';

const lines = ref([]);
const selectedStation = ref(null);
const selectedLine = ref(null);
const loading = ref(true);
const error = ref('');

const transferStations = computed(() => {
  const counts = {};

  lines.value.forEach(line => {
    line.stations.forEach(station => {
      counts[station.name] = (counts[station.name] || 0) + 1;
    });
  });

  return Object.keys(counts).filter(name => counts[name] > 1);
});

async function loadLines() {
  try {
    loading.value = true;
    error.value = '';
    lines.value = await ubahnApi.getLinesWithStations();
  } catch (err) {
    error.value = err.message || 'Die Streckendaten konnten nicht geladen werden.';
  } finally {
    loading.value = false;
  }
}

function selectStation(station, line) {
  selectedStation.value = station;
  selectedLine.value = line;
}

onMounted(loadLines);
</script>

<template>
  <section>
    <div class="section-header">
      <div>
        <h2>Streckennetz</h2>
        <p>Übersicht über Hauptlinie und Stadtlinie.</p>
      </div>

      <button class="secondary-button" @click="loadLines">
        Aktualisieren
      </button>
    </div>

    <p v-if="loading">Daten werden geladen...</p>

    <p v-else-if="error" class="error-message">
      {{ error }}
    </p>

    <div v-else class="network-grid">
      <LineCard
        v-for="line in lines"
        :key="line.id"
        :line="line"
        :transfer-stations="transferStations"
        @station-click="selectStation"
      />

      <aside v-if="selectedStation" class="info-panel">
        <h3>Stationsdetails</h3>

        <p v-if="!selectedStation">
          Klicke auf eine Station, um Details zu sehen.
        </p>

        <div v-else>
          <p>
            <strong>Name:</strong>
            {{ selectedStation.name }}
          </p>

          <p>
            <strong>Linie:</strong>
            {{ selectedLine.name }}
          </p>

          <p>
            <strong>Position:</strong>
            {{ selectedStation.position }}
          </p>

          <p>
            <strong>Fahrzeit zur vorherigen Station:</strong>
            {{ selectedStation.travelTimeFromPrevious }} min
          </p>

          <p v-if="transferStations.includes(selectedStation.name)" class="transfer-note">
            Diese Station ist eine Umsteigestation.
          </p>
        </div>
      </aside>
    </div>
  </section>
</template>