const API_BASE_URL = 'http://localhost:5000/api';

async function request(url, options = {}) {
  const response = await fetch(`${API_BASE_URL}${url}`, {
    headers: {
      'Content-Type': 'application/json',
      ...(options.headers || {})
    },
    ...options
  });

  if (!response.ok) {
    let errorMessage = 'Request failed';

    try {
      const errorData = await response.json();
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = response.statusText;
    }

    throw new Error(errorMessage);
  }

  if (response.status === 204) {
    return null;
  }

  return response.json();
}

export const ubahnApi = {
  getLines() {
    return request('/lines');
  },

  getLinesWithStations() {
    return request('/lines/with-stations');
  },

  createLine(line) {
    return request('/lines', {
      method: 'POST',
      body: JSON.stringify(line)
    });
  },

  updateLine(id, line) {
    return request(`/lines/${id}`, {
      method: 'PUT',
      body: JSON.stringify(line)
    });
  },

  deleteLine(id) {
    return request(`/lines/${id}`, {
      method: 'DELETE'
    });
  },

  getStations() {
    return request('/stations');
  },

  createStation(station) {
    return request('/stations', {
      method: 'POST',
      body: JSON.stringify(station)
    });
  },

  updateStation(id, station) {
    return request(`/stations/${id}`, {
      method: 'PUT',
      body: JSON.stringify(station)
    });
  },

  deleteStation(id) {
    return request(`/stations/${id}`, {
      method: 'DELETE'
    });
  },

  getLineStations() {
    return request('/linestations');
  },

  createLineStation(lineStation) {
    return request('/linestations', {
      method: 'POST',
      body: JSON.stringify(lineStation)
    });
  },

  updateLineStation(id, lineStation) {
    return request(`/linestations/${id}`, {
      method: 'PUT',
      body: JSON.stringify(lineStation)
    });
  },

  deleteLineStation(id) {
    return request(`/linestations/${id}`, {
      method: 'DELETE'
    });
  },

  getTrip(start, destination) {
    const query = new URLSearchParams({
      start,
      destination
    });

    return request(`/trips?${query.toString()}`);
  }
};