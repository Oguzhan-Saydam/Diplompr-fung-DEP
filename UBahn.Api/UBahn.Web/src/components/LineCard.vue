<script setup>
const props = defineProps({
  line: {
    type: Object,
    required: true
  },
  transferStations: {
    type: Array,
    required: true
  }
});

const emit = defineEmits(['station-click']);

function isTransferStation(stationName) {
  return props.transferStations.includes(stationName);
}
</script>

<template>
  <section class="line-card">
    <div class="line-header">
      <span
        class="line-color"
        :class="line.color === 'green' ? 'green' : 'blue'"
      ></span>

      <div>
        <h2>{{ line.name }}</h2>
        <p>{{ line.stations.length }} Stationen</p>
      </div>
    </div>

    <ul class="station-list">
      <li
        v-for="station in line.stations"
        :key="station.stationId + '-' + line.id"
        class="station-item"
        :class="{ transfer: isTransferStation(station.name) }"
        @click="emit('station-click', station, line)"
      >
        <span class="station-dot"></span>

        <div>
          <strong>{{ station.name }}</strong>
          <small>
            Position {{ station.position }}
            <span v-if="station.travelTimeFromPrevious > 0">
              · {{ station.travelTimeFromPrevious }} min von vorheriger Station
            </span>
          </small>
        </div>

        <span v-if="isTransferStation(station.name)" class="transfer-badge">
          Umsteigen
        </span>
      </li>
    </ul>
  </section>
</template>