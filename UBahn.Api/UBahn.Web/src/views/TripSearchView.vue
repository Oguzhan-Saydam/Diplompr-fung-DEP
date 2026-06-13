<script setup>
import { computed, onMounted, ref } from 'vue';
import { ubahnApi } from '../api/ubahnApi';
import TripResult from '../components/TripResult.vue';

const stations = ref([]);
const start = ref('');
const destination = ref('');
const result = ref(null);
const message = ref('');
const loading = ref(false);

const startError = computed(() => {
  if (!start.value.trim()) {
    return 'Startstation ist erforderlich.';
  }

  return '';
});

const destinationError = computed(() => {
  if (!destination.value.trim()) {
    return 'Zielstation ist erforderlich.';
  }

  if (start.value.trim() && start.value === destination.value) {
    return 'Start und Ziel dürfen nicht identisch sein.';
  }

  return '';
});

const formIsValid = computed(() => {
  return !startError.value && !destinationError.value;
});

async function loadStations() {
  try {
    stations.value = await ubahnApi.getStations();
  } catch {
    message.value = 'Stationen konnten nicht geladen werden.';
  }
}

async function searchTrip() {
  if (!formIsValid.value) {
    return;
  }

  try {
    loading.value = true;
    message.value = '';
    result.value = null;

    result.value = await ubahnApi.getTrip(start.value, destination.value);
  } catch (err) {
    message.value = err.message || 'Keine gültige Fahrt gefunden.';
  } finally {
    loading.value = false;
  }
}

onMounted(loadStations);
</script>

<template>
  <section>
    <div class="section-header">
      <div>
        <h2>Fahrt suchen</h2>
        <p>Berechne die Fahrtzeit zwischen zwei Stationen.</p>
      </div>
    </div>

    <form class="form-card" @submit.prevent="searchTrip">
      <div class="form-field">
        <label for="start">Von</label>

        <select id="start" v-model="start">
          <option value="">Startstation wählen</option>
          <option
            v-for="station in stations"
            :key="station.id"
            :value="station.name"
          >
            {{ station.name }}
          </option>
        </select>

        <small v-if="startError" class="field-error">
          {{ startError }}
        </small>
      </div>

      <div class="form-field">
        <label for="destination">Nach</label>

        <select id="destination" v-model="destination">
          <option value="">Zielstation wählen</option>
          <option
            v-for="station in stations"
            :key="station.id"
            :value="station.name"
          >
            {{ station.name }}
          </option>
        </select>

        <small v-if="destinationError" class="field-error">
          {{ destinationError }}
        </small>
      </div>

      <button
        class="primary-button"
        type="submit"
        :disabled="!formIsValid || loading"
      >
        {{ loading ? 'Wird berechnet...' : 'Fahrt berechnen' }}
      </button>
    </form>

    <p v-if="message" class="error-message">
      {{ message }}
    </p>

    <TripResult
      v-if="result"
      :result="result"
    />
  </section>
</template>