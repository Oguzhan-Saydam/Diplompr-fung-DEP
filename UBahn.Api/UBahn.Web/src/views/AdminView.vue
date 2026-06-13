<script setup>
import { computed, onMounted, ref } from 'vue';
import { ubahnApi } from '../api/ubahnApi';

const lines = ref([]);
const stations = ref([]);
const lineStations = ref([]);

const loading = ref(false);
const message = ref('');
const error = ref('');

const lineForm = ref({
  id: null,
  name: '',
  color: 'blue'
});

const stationForm = ref({
  id: null,
  name: ''
});

const lineStationForm = ref({
  id: null,
  lineId: '',
  stationId: '',
  position: '',
  travelTimeFromPrevious: 0
});

const lineNameError = computed(() => {
  const name = lineForm.value.name.trim();

  if (!name) return 'Linienname ist erforderlich.';
  if (name.length < 3) return 'Linienname muss mindestens 3 Zeichen haben.';
  if (name.length > 30) return 'Linienname darf maximal 30 Zeichen haben.';

  return '';
});

const lineFormValid = computed(() => {
  return !lineNameError.value && lineForm.value.color;
});

const stationNameError = computed(() => {
  const name = stationForm.value.name.trim();

  if (!name) return 'Stationsname ist erforderlich.';
  if (name.length < 3) return 'Stationsname muss mindestens 3 Zeichen haben.';
  if (name.length > 40) return 'Stationsname darf maximal 40 Zeichen haben.';

  const duplicate = stations.value.some(station =>
    station.name.toLowerCase() === name.toLowerCase() &&
    station.id !== stationForm.value.id
  );

  if (duplicate) return 'Eine Station mit diesem Namen existiert bereits.';

  return '';
});

const stationFormValid = computed(() => {
  return !stationNameError.value;
});

const lineStationErrors = computed(() => {
  const errors = {};

  const lineId = Number(lineStationForm.value.lineId);
  const stationId = Number(lineStationForm.value.stationId);
  const position = Number(lineStationForm.value.position);
  const travelTime = Number(lineStationForm.value.travelTimeFromPrevious);

  if (!lineId) {
    errors.lineId = 'Linie ist erforderlich.';
  }

  if (!stationId) {
    errors.stationId = 'Station ist erforderlich.';
  }

  if (!Number.isInteger(position) || position < 1) {
    errors.position = 'Position muss eine positive Ganzzahl sein.';
  }

  const duplicatePosition = lineStations.value.some(item =>
    item.lineId === lineId &&
    item.position === position &&
    item.id !== lineStationForm.value.id
  );

  if (duplicatePosition) {
    errors.position = 'Diese Position ist auf dieser Linie bereits vergeben.';
  }

  if (!Number.isInteger(travelTime) || travelTime < 0 || travelTime > 60) {
    errors.travelTimeFromPrevious = 'Fahrzeit muss zwischen 0 und 60 Minuten liegen.';
  }

  return errors;
});

const lineStationFormValid = computed(() => {
  return Object.keys(lineStationErrors.value).length === 0;
});

async function loadAll() {
  try {
    loading.value = true;
    error.value = '';
    message.value = '';

    const [loadedLines, loadedStations, loadedLineStations] = await Promise.all([
      ubahnApi.getLines(),
      ubahnApi.getStations(),
      ubahnApi.getLineStations()
    ]);

    lines.value = loadedLines;
    stations.value = loadedStations;
    lineStations.value = loadedLineStations;
  } catch (err) {
    error.value = err.message || 'Daten konnten nicht geladen werden.';
  } finally {
    loading.value = false;
  }
}

function resetLineForm() {
  lineForm.value = {
    id: null,
    name: '',
    color: 'blue'
  };
}

function editLine(line) {
  lineForm.value = {
    id: line.id,
    name: line.name,
    color: line.color
  };
}

async function saveLine() {
  if (!lineFormValid.value) return;

  const payload = {
    name: lineForm.value.name.trim(),
    color: lineForm.value.color
  };

  try {
    if (lineForm.value.id) {
      await ubahnApi.updateLine(lineForm.value.id, {
        id: lineForm.value.id,
        ...payload
      });
      message.value = 'Linie wurde aktualisiert.';
    } else {
      await ubahnApi.createLine(payload);
      message.value = 'Linie wurde erstellt.';
    }

    resetLineForm();
    await loadAll();
  } catch (err) {
    error.value = err.message || 'Linie konnte nicht gespeichert werden.';
  }
}

function lineHasStations(lineId) {
  return lineStations.value.some(item => item.lineId === lineId);
}

async function deleteLine(line) {
  if (lineHasStations(line.id)) {
    error.value = 'Diese Linie enthält noch Stationen. Entferne zuerst die Zuordnungen.';
    return;
  }

  if (!confirm(`Linie "${line.name}" wirklich löschen?`)) return;

  try {
    await ubahnApi.deleteLine(line.id);
    message.value = 'Linie wurde gelöscht.';
    await loadAll();
  } catch (err) {
    error.value = err.message || 'Linie konnte nicht gelöscht werden.';
  }
}

function resetStationForm() {
  stationForm.value = {
    id: null,
    name: ''
  };
}

function editStation(station) {
  stationForm.value = {
    id: station.id,
    name: station.name
  };
}

async function saveStation() {
  if (!stationFormValid.value) return;

  const payload = {
    name: stationForm.value.name.trim()
  };

  try {
    if (stationForm.value.id) {
      await ubahnApi.updateStation(stationForm.value.id, {
        id: stationForm.value.id,
        ...payload
      });
      message.value = 'Station wurde aktualisiert.';
    } else {
      await ubahnApi.createStation(payload);
      message.value = 'Station wurde erstellt.';
    }

    resetStationForm();
    await loadAll();
  } catch (err) {
    error.value = err.message || 'Station konnte nicht gespeichert werden.';
  }
}

function stationIsUsed(stationId) {
  return lineStations.value.some(item => item.stationId === stationId);
}

async function deleteStation(station) {
  if (stationIsUsed(station.id)) {
    error.value = 'Diese Station ist noch einer Linie zugeordnet. Entferne zuerst die Zuordnung.';
    return;
  }

  if (!confirm(`Station "${station.name}" wirklich löschen?`)) return;

  try {
    await ubahnApi.deleteStation(station.id);
    message.value = 'Station wurde gelöscht.';
    await loadAll();
  } catch (err) {
    error.value = err.message || 'Station konnte nicht gelöscht werden.';
  }
}

function resetLineStationForm() {
  lineStationForm.value = {
    id: null,
    lineId: '',
    stationId: '',
    position: '',
    travelTimeFromPrevious: 0
  };
}

function editLineStation(item) {
  lineStationForm.value = {
    id: item.id,
    lineId: item.lineId,
    stationId: item.stationId,
    position: item.position,
    travelTimeFromPrevious: item.travelTimeFromPrevious
  };
}

async function saveLineStation() {
  if (!lineStationFormValid.value) return;

  const payload = {
    lineId: Number(lineStationForm.value.lineId),
    stationId: Number(lineStationForm.value.stationId),
    position: Number(lineStationForm.value.position),
    travelTimeFromPrevious: Number(lineStationForm.value.travelTimeFromPrevious)
  };

  try {
    if (lineStationForm.value.id) {
      await ubahnApi.updateLineStation(lineStationForm.value.id, {
        id: lineStationForm.value.id,
        ...payload
      });
      message.value = 'Fahrzeit / Stationszuordnung wurde aktualisiert.';
    } else {
      await ubahnApi.createLineStation(payload);
      message.value = 'Fahrzeit / Stationszuordnung wurde erstellt.';
    }

    resetLineStationForm();
    await loadAll();
  } catch (err) {
    error.value = err.message || 'Fahrzeit konnte nicht gespeichert werden.';
  }
}

async function deleteLineStation(item) {
  if (!confirm('Diese Stationszuordnung wirklich löschen?')) return;

  try {
    await ubahnApi.deleteLineStation(item.id);
    message.value = 'Stationszuordnung wurde gelöscht.';
    await loadAll();
  } catch (err) {
    error.value = err.message || 'Stationszuordnung konnte nicht gelöscht werden.';
  }
}

function getLineName(lineId) {
  return lines.value.find(line => line.id === lineId)?.name || `Linie ${lineId}`;
}

function getStationName(stationId) {
  return stations.value.find(station => station.id === stationId)?.name || `Station ${stationId}`;
}

onMounted(loadAll);
</script>

<template>
  <section>
    <div class="section-header">
      <div>
        <h2>Admin-Bereich</h2>
        <p>Verwaltung von Linien, Stationen und Fahrzeiten.</p>
      </div>

      <button class="secondary-button" @click="loadAll">
        Aktualisieren
      </button>
    </div>

    <p v-if="loading">Daten werden geladen...</p>

    <p v-if="message" class="success-message">
      {{ message }}
    </p>

    <p v-if="error" class="error-message">
      {{ error }}
    </p>

    <div class="admin-grid">
      <section class="admin-card">
        <h3>Linien verwalten</h3>

        <div class="form-field">
          <label>Name</label>
          <input v-model="lineForm.name" type="text" />
          <small v-if="lineNameError" class="field-error">{{ lineNameError }}</small>
        </div>

        <div class="form-field">
          <label>Farbe</label>
          <select v-model="lineForm.color">
            <option value="blue">blue</option>
            <option value="green">green</option>
          </select>
        </div>

        <div class="button-row">
          <button class="primary-button" :disabled="!lineFormValid" @click="saveLine">
            {{ lineForm.id ? 'Linie speichern' : 'Linie erstellen' }}
          </button>

          <button class="secondary-button" @click="resetLineForm">
            Abbrechen
          </button>
        </div>

        <table>
          <thead>
            <tr>
              <th>Name</th>
              <th>Farbe</th>
              <th>Aktionen</th>
            </tr>
          </thead>

          <tbody>
            <tr v-for="line in lines" :key="line.id">
              <td>{{ line.name }}</td>
              <td>{{ line.color }}</td>
              <td>
                <button class="small-button" @click="editLine(line)">Bearbeiten</button>
                <button class="small-button danger" @click="deleteLine(line)">Löschen</button>
              </td>
            </tr>
          </tbody>
        </table>
      </section>

      <section class="admin-card">
        <h3>Stationen verwalten</h3>

        <div class="form-field">
          <label>Name</label>
          <input v-model="stationForm.name" type="text" />
          <small v-if="stationNameError" class="field-error">{{ stationNameError }}</small>
        </div>

        <div class="button-row">
          <button class="primary-button" :disabled="!stationFormValid" @click="saveStation">
            {{ stationForm.id ? 'Station speichern' : 'Station erstellen' }}
          </button>

          <button class="secondary-button" @click="resetStationForm">
            Abbrechen
          </button>
        </div>

        <table>
          <thead>
            <tr>
              <th>Name</th>
              <th>Aktionen</th>
            </tr>
          </thead>

          <tbody>
            <tr v-for="station in stations" :key="station.id">
              <td>{{ station.name }}</td>
              <td>
                <button class="small-button" @click="editStation(station)">Bearbeiten</button>
                <button class="small-button danger" @click="deleteStation(station)">Löschen</button>
              </td>
            </tr>
          </tbody>
        </table>
      </section>

      <section class="admin-card wide">
        <h3>Fahrzeiten und Reihenfolge verwalten</h3>

        <div class="line-station-form">
          <div class="form-field">
            <label>Linie</label>
            <select v-model="lineStationForm.lineId">
              <option value="">Linie wählen</option>
              <option v-for="line in lines" :key="line.id" :value="line.id">
                {{ line.name }}
              </option>
            </select>
            <small v-if="lineStationErrors.lineId" class="field-error">
              {{ lineStationErrors.lineId }}
            </small>
          </div>

          <div class="form-field">
            <label>Station</label>
            <select v-model="lineStationForm.stationId">
              <option value="">Station wählen</option>
              <option v-for="station in stations" :key="station.id" :value="station.id">
                {{ station.name }}
              </option>
            </select>
            <small v-if="lineStationErrors.stationId" class="field-error">
              {{ lineStationErrors.stationId }}
            </small>
          </div>

          <div class="form-field">
            <label>Position</label>
            <input v-model.number="lineStationForm.position" type="number" min="1" />
            <small v-if="lineStationErrors.position" class="field-error">
              {{ lineStationErrors.position }}
            </small>
          </div>

          <div class="form-field">
            <label>Fahrzeit zur vorherigen Station</label>
            <input
              v-model.number="lineStationForm.travelTimeFromPrevious"
              type="number"
              min="0"
              max="60"
            />
            <small v-if="lineStationErrors.travelTimeFromPrevious" class="field-error">
              {{ lineStationErrors.travelTimeFromPrevious }}
            </small>
          </div>
        </div>

        <div class="button-row">
          <button
            class="primary-button"
            :disabled="!lineStationFormValid"
            @click="saveLineStation"
          >
            {{ lineStationForm.id ? 'Fahrzeit speichern' : 'Zuordnung erstellen' }}
          </button>

          <button class="secondary-button" @click="resetLineStationForm">
            Abbrechen
          </button>
        </div>

        <table>
          <thead>
            <tr>
              <th>Linie</th>
              <th>Station</th>
              <th>Position</th>
              <th>Fahrzeit</th>
              <th>Aktionen</th>
            </tr>
          </thead>

          <tbody>
            <tr v-for="item in lineStations" :key="item.id">
              <td>{{ getLineName(item.lineId) }}</td>
              <td>{{ getStationName(item.stationId) }}</td>
              <td>{{ item.position }}</td>
              <td>{{ item.travelTimeFromPrevious }} min</td>
              <td>
                <button class="small-button" @click="editLineStation(item)">Bearbeiten</button>
                <button class="small-button danger" @click="deleteLineStation(item)">Löschen</button>
              </td>
            </tr>
          </tbody>
        </table>
      </section>
    </div>
  </section>
</template>