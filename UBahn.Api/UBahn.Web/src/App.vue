<template>
  <div class="app">
    <header class="topbar">
      <div>
        <h1>U-Bahn</h1>
        <p>Route network and trip planner</p>
      </div>

      <nav>
        <RouterLink to="/network">Streckennetz</RouterLink>
        <RouterLink to="/trip">Fahrt suchen</RouterLink>
        <RouterLink to="/admin">Admin</RouterLink>
      </nav>
    </header>

    <main class="page">
      <RouterView />
    </main>
  </div>
</template>