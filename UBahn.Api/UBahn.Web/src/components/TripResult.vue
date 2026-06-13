<script setup>
defineProps({
  result: {
    type: Object,
    required: true
  }
});
</script>

<template>
  <div class="trip-result">
    <div class="trip-summary">
      <div>
        <strong>{{ result.travelTime }}</strong>
        <span>Minuten</span>
      </div>

      <div>
        <strong>{{ result.numberOfStations }}</strong>
        <span>Stationen</span>
      </div>

      <div>
        <strong>0</strong>
        <span>Umstiege</span>
      </div>
    </div>

    <p>
      <strong>Linie:</strong>
      {{ result.line }}
    </p>

    <p>
      <strong>Von:</strong>
      {{ result.start }}
    </p>

    <p>
      <strong>Nach:</strong>
      {{ result.destination }}
    </p>

    <div>
      <strong>Zwischenstationen:</strong>

      <ul v-if="result.intermediateStations.length > 0">
        <li
          v-for="station in result.intermediateStations"
          :key="station"
        >
          {{ station }}
        </li>
      </ul>

      <p v-else>Keine Zwischenstationen.</p>
    </div>
  </div>
</template>