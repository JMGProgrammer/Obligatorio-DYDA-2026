type Asset = number;

function normalizar(valor: string) {
  return valor.toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g, '').replace(/[^a-z0-9]+/g, '-').replace(/(^-|-$)/g, '');
}

const equipos: Record<string, Asset> = {
  albion: require('../../assets/teams/football/albion.png'),
  'boston-river': require('../../assets/teams/football/boston-river.png'),
  'central-espanol': require('../../assets/teams/football/central-espanol-fc.png'),
  'central-espanol-fc': require('../../assets/teams/football/central-espanol-fc.png'),
  cerro: require('../../assets/teams/football/cerro.png'),
  'cerro-largo': require('../../assets/teams/football/cerro-largo.png'),
  danubio: require('../../assets/teams/football/danubio.png'),
  'deportivo-maldonado': require('../../assets/teams/football/dep-maldonado.png'),
  defensor: require('../../assets/teams/football/defensor-sporting.webp'),
  'defensor-sporting': require('../../assets/teams/football/defensor-sporting.webp'),
  juventud: require('../../assets/teams/football/juventud-lp.png'),
  'juventud-de-las-piedras': require('../../assets/teams/football/juventud-lp.png'),
  liverpool: require('../../assets/teams/football/liverpool.webp'),
  nacional: require('../../assets/teams/football/nacional.png'),
  penarol: require('../../assets/teams/football/penarol.png'),
  'plaza-colonia': require('../../assets/teams/football/plaza-colonia.png'),
  progreso: require('../../assets/teams/football/progreso.png'),
  racing: require('../../assets/teams/football/racing.png'),
  torque: require('../../assets/teams/football/torque.png'),
  'montevideo-city-torque': require('../../assets/teams/football/torque.png'),
  wanderers: require('../../assets/teams/football/wanderers.webp'),

  aguada: require('../../assets/teams/basketball/aguada.png'),
  '25-de-agosto': require('../../assets/teams/basketball/25-de-agosto.png'),
  albatros: require('../../assets/teams/basketball/albatros.png'),
  ateneo: require('../../assets/teams/basketball/ateneo.jpg'),
  auriblanco: require('../../assets/teams/basketball/auriblanco.png'),
  bigua: require('../../assets/teams/basketball/bigua.png'),
  bohemios: require('../../assets/teams/basketball/bohemios.png'),
  atenas: require('../../assets/teams/basketball/ca-atenas.png'),
  cader: require('../../assets/teams/basketball/cader.webp'),
  capitol: require('../../assets/teams/basketball/capitol.png'),
  capurro: require('../../assets/teams/basketball/capurro.png'),
  'colon-fc': require('../../assets/teams/basketball/colon-fc.png'),
  colon: require('../../assets/teams/basketball/colon-fc.png'),
  cordon: require('../../assets/teams/basketball/cordon.png'),
  'defensores-de-maronas': require('../../assets/teams/basketball/defensores-de-maronas.png'),
  goes: require('../../assets/teams/basketball/goes.png'),
  'hebraica-macabi': require('../../assets/teams/basketball/hebraica-macabi.png'),
  lagomar: require('../../assets/teams/basketball/lagomar.png'),
  larranaga: require('../../assets/teams/basketball/larranaga.png'),
  'larre-borges': require('../../assets/teams/basketball/larreborges.png'),
  larreborges: require('../../assets/teams/basketball/larreborges.png'),
  layva: require('../../assets/teams/basketball/layva.png'),
  malvin: require('../../assets/teams/basketball/malvin.png'),
  marne: require('../../assets/teams/basketball/marne.png'),
  'montevideo-bbc': require('../../assets/teams/basketball/montevideo-bbc.png'),
  'nacional-basquetbol': require('../../assets/teams/basketball/nacional-basquetbol.png'),
  olimpia: require('../../assets/teams/basketball/olimpia.png'),
  'olivol-mundial': require('../../assets/teams/basketball/olivol-mundial.png'),
  'penarol-basquetbol': require('../../assets/teams/basketball/penarol-basquetbol.png'),
  reducto: require('../../assets/teams/basketball/reducto.png'),
  'san-telmo': require('../../assets/teams/basketball/san-telmo.png'),
  'san-telmo-rapido-sport': require('../../assets/teams/basketball/san-telmo.png'),
  sayago: require('../../assets/teams/basketball/sayago.png'),
  stockolmo: require('../../assets/teams/basketball/stockolmo.png'),
  tabare: require('../../assets/teams/basketball/tabare.png'),
  trouville: require('../../assets/teams/basketball/trouville.png'),
  'union-atletica': require('../../assets/teams/basketball/union-atletica.png'),
  'urunday-universitario': require('../../assets/teams/basketball/urunday.webp'),
  urunday: require('../../assets/teams/basketball/urunday.webp'),
  urupan: require('../../assets/teams/basketball/urupan.png'),
  verdirrojo: require('../../assets/teams/basketball/verdirrojo.png'),
  welcome: require('../../assets/teams/basketball/welcome.png'),
  yale: require('../../assets/teams/basketball/yale.png')
};

const competiciones: Record<string, Asset> = {
  'campeonato-uruguayo': require('../../assets/competitions/campeonato-uruguayo.png'),
  'liga-uruguaya-de-basquetbol': require('../../assets/competitions/liga-uruguaya-basquetbol.png'),
  'liga-de-ascenso': require('../../assets/competitions/liga-de-ascenso.png'),
  'liga-de-ascenso-lda': require('../../assets/competitions/liga-de-ascenso.png'),
  'divisional-tercera-de-ascenso-dta': require('../../assets/competitions/dta.png'),
  dta: require('../../assets/competitions/dta.png')
};

export function logoEquipo(nombre: string) {
  return equipos[normalizar(nombre)];
}

export function logoCampeonato(nombre: string) {
  return competiciones[normalizar(nombre)];
}
