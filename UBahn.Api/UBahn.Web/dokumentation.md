# U-Bahn Web Frontend Documentation

## 1. Start Instructions

The frontend was developed with Vue 3, the Composition API, Vue Router and Vite.

Before starting the frontend, the backend REST API from the PRG2 module must be running on:

```text
http://localhost:5000
```

The frontend can be started with the following commands:

```bash
npm install
npm run dev
```

After starting the application, it is available at:

```text
http://localhost:5173
```

The application contains three main routes:

```text
/network  - route network view
/trip     - trip search view
/admin    - admin area
```

---

## 2. Application Structure

The application is structured as follows:

```text
src
├── api
│   └── ubahnApi.js
├── router
│   └── index.js
├── views
│   ├── NetworkView.vue
│   ├── TripSearchView.vue
│   └── AdminView.vue
├── components
│   ├── LineCard.vue
│   ├── TripResult.vue
│   └── AdminStationForm.vue
├── App.vue
├── main.js
└── style.css
```

### `api/ubahnApi.js`

This file contains the API client. All communication with the backend REST API is handled there. The advantage of this structure is that the components do not directly depend on the concrete fetch calls. If the backend URL or endpoint structure changes, it can be adjusted in one place.

### `router/index.js`

This file defines the routes of the application using Vue Router. The application has separate routes for the route network, trip search and admin area.

### `views`

The `views` folder contains the main pages of the application:

* `NetworkView.vue`: shows the route network for travelers.
* `TripSearchView.vue`: allows travelers to search a trip between two stations.
* `AdminView.vue`: allows employees to manage lines, stations and travel times.

### `components`

Reusable UI parts are stored in the `components` folder:

* `LineCard.vue`: displays one line with its stations.
* `TripResult.vue`: displays the result of a trip query.
* `AdminStationForm.vue`: prepared as a reusable admin form component.

---

## 3. Backend Connection

The frontend connects to the PRG2 backend API.

The API base URL is:

```text
http://localhost:5000/api
```

The following backend endpoints are used:

```text
GET    /api/lines/with-stations
GET    /api/trips?start={start}&destination={destination}

GET    /api/lines
POST   /api/lines
PUT    /api/lines/{id}
DELETE /api/lines/{id}

GET    /api/stations
POST   /api/stations
PUT    /api/stations/{id}
DELETE /api/stations/{id}

GET    /api/linestations
POST   /api/linestations
PUT    /api/linestations/{id}
DELETE /api/linestations/{id}
```

The frontend does not use mock data in the final version because the backend connection works. The API client is still separated in `ubahnApi.js`, so a mock implementation could easily be added later with the same function names.

---

## 4. Routing

Vue Router is used for navigation.

The routes are:

| Route      | View                 | Purpose                                 |
| ---------- | -------------------- | --------------------------------------- |
| `/network` | `NetworkView.vue`    | Shows the route network                 |
| `/trip`    | `TripSearchView.vue` | Allows trip search between two stations |
| `/admin`   | `AdminView.vue`      | Allows management of master data        |

The root path `/` redirects to `/network`.

This structure was chosen because the application has three clearly separated areas: route overview, trip query and administration.

---

## 5. Traveler Area

### Route Network View

The route network view displays the two lines:

* Hauptlinie
* Stadtlinie

Each line is displayed with its stations in the correct order. The lines are visually distinguishable by their colors.

The transfer station `Hauptbahnhof` is highlighted because it appears on both lines.

Stations are interactive. When the user clicks on a station, additional information is shown, including:

* station name
* line
* position on the line
* travel time from the previous station
* whether it is a transfer station

### Trip Search View

The trip search view allows the user to select a start station and a destination station.

After submitting the form, the frontend calls the backend endpoint:

```text
GET /api/trips?start={start}&destination={destination}
```

The result shows:

* travel time
* number of stations
* number of transfers
* intermediate stations

Example:

```text
Start: Parkhaus
Destination: Hauptbahnhof
Travel time: 11 minutes
Number of stations: 3
Transfers: 0
Intermediate station: Einkaufsstrasse
```

If the backend returns an error, for example because the stations are not on the same line, the frontend shows a clear error message.

---

## 6. Admin Area

The admin area is clearly separated from the traveler area through its own route `/admin`.

Authentication is not implemented because it is not required by the task.

The admin area allows the management of:

* lines
* stations
* station assignments to lines
* travel times
* station order on a line

### Lines

The user can create, edit and delete lines.

Each line contains:

* name
* color

### Stations

The user can create, edit and delete stations.

Each station contains:

* name

### Travel Times and Station Order

The relation between a line and a station is managed through line-station entries.

Each entry contains:

* line
* station
* position on the line
* travel time from the previous station

This matches the backend model `LineStation`.

The order of stations on a line is controlled through the `position` value.

---

## 7. Validation Rules

The backend does not perform input validation, so validation is implemented in the frontend before data is sent to the REST API.

The following validation rules are used:

### Rule 1: Required Fields

Important input fields must not be empty.

Examples:

* line name is required
* station name is required
* line selection is required when assigning a station to a line
* station selection is required when assigning a station to a line
* start and destination station are required for trip search

If a required field is empty, saving or submitting is prevented and an error message is shown next to the field.

### Rule 2: Name Length

Line and station names must have a reasonable length.

For line names:

```text
minimum length: 3 characters
maximum length: 30 characters
```

For station names:

```text
minimum length: 3 characters
maximum length: 40 characters
```

This prevents empty or unrealistic names.

### Rule 3: Unique Station Names

A station name must be unique. The frontend checks whether another station with the same name already exists.

This prevents duplicate station entries such as two separate stations named `Parkhaus`.

### Rule 4: Position Validation

The position of a station on a line must be a positive integer.

Additionally, the same position must not be used twice on the same line. This ensures that the order of stations remains clear.

### Rule 5: Travel Time Validation

The travel time from the previous station must be an integer between 0 and 60 minutes.

The value 0 is allowed for the first station of a line because there is no previous station.

If the input is invalid:

* the save button is disabled
* an error message is shown directly next to the affected field
* no request is sent to the backend

---

## 8. Delete Behavior

The delete behavior was chosen to avoid inconsistent data.

### Deleting Lines

A line can only be deleted if it no longer contains station assignments.

If a line still contains stations, the frontend prevents deletion and shows the message that the station assignments must be removed first.

This behavior was chosen because deleting a line with existing stations could leave unclear or broken data relationships.

### Deleting Stations

A station can only be deleted if it is not assigned to a line.

If the station is still used in a line-station assignment, deletion is prevented and the user is informed.

This behavior was chosen to protect the route network from invalid data.

### Deleting Line-Station Assignments

Line-station assignments can be deleted directly after confirmation. This removes a station from a specific line without deleting the station itself.

---

## 9. Styling and Layout Decisions

The application uses a simple responsive design.

On desktop, the available space is used with multiple columns, especially in the route network and admin area.

On mobile, the layout changes to a single-column card layout. This follows the provided mockups, where the main views are shown in a mobile format.

The visual design uses:

* cards for grouped content
* clear navigation buttons
* different colors for different lines
* highlighted transfer stations
* direct validation feedback next to form fields

The goal was to keep the interface simple, readable and close to the given mockups without copying every visual detail exactly.

---

## 10. Open Points

The application currently uses the real backend API and no mock fallback is active.

If the backend is not running, the frontend shows error messages when data cannot be loaded. A mock fallback could be added later inside `ubahnApi.js`, because all backend access is already encapsulated in that file.
