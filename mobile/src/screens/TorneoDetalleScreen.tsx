import React, { useEffect, useState } from 'react';
import { ActivityIndicator, Image, ScrollView, StyleSheet, Text, TouchableOpacity, View } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { Ionicons } from '@expo/vector-icons';
import { useNavigation, useRoute } from '@react-navigation/native';
import { deportesService } from '../services/deportesService';
import { CompeticionReadDTO, PartidoReadDTO, StandingsReadDTO, TemporadaReadDTO } from '../types';
import { logoCampeonato, logoEquipo } from '../constants/sportsAssets';

export default function TorneoDetalleScreen() {
  const route = useRoute<any>();
  const navigation = useNavigation<any>();
  const [torneo, setTorneo] = useState<CompeticionReadDTO | null>(null);
  const [temporada, setTemporada] = useState<TemporadaReadDTO | null>(null);
  const [tabla, setTabla] = useState<StandingsReadDTO[]>([]);
  const [partidos, setPartidos] = useState<PartidoReadDTO[]>([]);
  const [cargando, setCargando] = useState(true);

  useEffect(() => {
    (async () => {
      const [competiciones, temporadas] = await Promise.all([
        deportesService.listarCompeticiones(),
        deportesService.listarTemporadas()
      ]);
      const actual = competiciones.find((item) => item.id === route.params.competicionId) ?? null;
      const activa = temporadas.find((item) => item.competicionId === route.params.competicionId && item.estado !== 'finalizada')
        ?? temporadas.find((item) => item.competicionId === route.params.competicionId)
        ?? null;
      setTorneo(actual);
      setTemporada(activa);
      if (activa) {
        const [posiciones, encuentros] = await Promise.all([
          deportesService.listarTabla(activa.id),
          deportesService.listarPartidos(activa.id)
        ]);
        setTabla(posiciones);
        setPartidos(encuentros);
      }
    })()
      .catch(() => navigation.navigate('Error', { titulo: 'Torneo no disponible', mensaje: 'No se pudo cargar el torneo. Intentalo de nuevo.' }))
      .finally(() => setCargando(false));
  }, [route.params.competicionId, navigation]);

  if (cargando) return <SafeAreaView style={styles.carga}><ActivityIndicator size="large" color="#2563eb" /></SafeAreaView>;

  const logo = torneo?.urlLogo ? { uri: torneo.urlLogo } : logoCampeonato(torneo?.nombre ?? '');
  const proximos = partidos.filter((partido) => partido.estado === 'programado').slice(0, 6);

  return <SafeAreaView style={styles.container} edges={['top']}>
    <ScrollView contentContainerStyle={styles.contenido}>
      <TouchableOpacity style={styles.volver} onPress={() => navigation.goBack()}>
        <Ionicons name="arrow-back" size={23} color="#2563eb" />
        <Text style={styles.volverTexto}>Torneos</Text>
      </TouchableOpacity>

      <View style={styles.hero}>
        {logo ? <Image source={logo} style={styles.logoCompeticion} resizeMode="contain" /> : <View style={styles.logoFallback}><Ionicons name="trophy-outline" size={28} color="#2563eb" /></View>}
        <View style={styles.heroCopy}>
          <Text style={styles.deporte}>{capitalizar(torneo?.deporteNombre ?? '')}</Text>
          <Text style={styles.titulo}>{torneo?.nombre ?? 'Torneo'}</Text>
          <Text style={styles.meta}>{capitalizar(torneo?.formato ?? '')} · {capitalizar(torneo?.ambito ?? '')}</Text>
          <Text style={styles.temporada}>{temporada?.etiqueta ?? 'Sin temporada activa'}</Text>
        </View>
      </View>

      <View style={styles.tablaCard}>
        <View style={styles.tablaTituloFila}>
          <View><Text style={styles.tablaTitulo}>Clasificación</Text><Text style={styles.tablaSubtitulo}>Temporada {temporada?.etiqueta ?? 'actual'}</Text></View>
          <Ionicons name="podium-outline" size={25} color="#2563eb" />
        </View>
        <View style={styles.columnas}><Text style={styles.colEquipo}>EQUIPO</Text><Text style={styles.col}>PJ</Text><Text style={styles.col}>DIF</Text><Text style={styles.col}>PTS</Text></View>
        {tabla.map((fila, indice) => <Fila key={fila.equipoId} fila={fila} posicion={indice + 1} />)}
      </View>

      <View style={styles.partidosCard}>
        <View style={styles.tablaTituloFila}>
          <View><Text style={styles.tablaTitulo}>Próximos partidos</Text><Text style={styles.tablaSubtitulo}>Fixture de la temporada</Text></View>
          <Ionicons name="calendar-outline" size={24} color="#2563eb" />
        </View>
        {proximos.map((partido) => <TouchableOpacity key={partido.id} style={styles.partido} onPress={() => navigation.navigate('PartidoDetalle', { partidoId: partido.id })}>
          <View style={styles.partidoFecha}>
            <Text style={styles.partidoDia}>{new Date(partido.programadoEn).toLocaleDateString('es-UY', { day: '2-digit', month: 'short' })}</Text>
            <Text style={styles.partidoHora}>{new Date(partido.programadoEn).toLocaleTimeString('es-UY', { hour: '2-digit', minute: '2-digit' })}</Text>
          </View>
          <View style={styles.partidoEquipos}>
            <EquipoFixture nombre={partido.equipoLocalNombre} />
            <EquipoFixture nombre={partido.equipoVisitanteNombre} />
          </View>
          <Ionicons name="chevron-forward" size={18} color="#94a3b8" />
        </TouchableOpacity>)}
        {proximos.length === 0 ? <Text style={styles.sinPartidos}>No hay próximos partidos cargados.</Text> : null}
      </View>
    </ScrollView>
  </SafeAreaView>;
}

function Fila({ fila, posicion }: { fila: StandingsReadDTO; posicion: number }) {
  const logo = logoEquipo(fila.equipoNombre);
  const color = posicion === 1 ? '#ecfdf3' : posicion >= 6 ? '#f8fafc' : '#fff';
  return <View style={[styles.fila, { backgroundColor: color }]}>
    <Text style={[styles.posicion, posicion === 1 && styles.posicionLider]}>{posicion}</Text>
    <View style={styles.equipoCelda}>{logo ? <Image source={logo} style={styles.escudo} resizeMode="contain" /> : <Ionicons name="shield-outline" size={23} color="#64748b" />}<Text style={[styles.equipoNombre, posicion === 1 && styles.equipoNombreLider]} numberOfLines={1}>{fila.equipoNombre}</Text></View>
    <Text style={styles.numero}>{fila.pj}</Text><Text style={styles.numero}>{fila.dg > 0 ? `+${fila.dg}` : fila.dg}</Text><Text style={[styles.numero, posicion === 1 && styles.puntosLider]}>{fila.pts}</Text>
  </View>;
}

function EquipoFixture({ nombre }: { nombre: string }) {
  const logo = logoEquipo(nombre);
  return <View style={styles.equipoFixture}>{logo ? <Image source={logo} style={styles.escudoFixture} resizeMode="contain" /> : <Ionicons name="shield-outline" size={20} color="#64748b" />}<Text style={styles.nombreFixture} numberOfLines={1}>{nombre}</Text></View>;
}

function capitalizar(texto: string) { return texto ? texto.charAt(0).toUpperCase() + texto.slice(1).toLowerCase() : ''; }

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#f8fafc' },
  carga: { flex: 1, justifyContent: 'center', alignItems: 'center' },
  contenido: { padding: 20, paddingBottom: 42 },
  volver: { flexDirection: 'row', alignItems: 'center', gap: 7, marginBottom: 18 },
  volverTexto: { color: '#2563eb', fontWeight: '800', fontSize: 17 },
  hero: { backgroundColor: '#eaf3ff', borderRadius: 24, padding: 21, flexDirection: 'row', alignItems: 'center', marginBottom: 14 },
  logoCompeticion: { width: 66, height: 66 },
  logoFallback: { width: 66, height: 66, borderRadius: 19, backgroundColor: '#d8eaff', alignItems: 'center', justifyContent: 'center' },
  heroCopy: { flex: 1, marginLeft: 16 },
  deporte: { color: '#2563eb', fontSize: 12, fontWeight: '900', textTransform: 'uppercase', letterSpacing: .5 },
  titulo: { color: '#0f172a', fontSize: 26, fontWeight: '900', marginTop: 4 },
  meta: { color: '#64748b', fontSize: 14, marginTop: 4 },
  temporada: { color: '#15803d', fontWeight: '800', marginTop: 10 },
  tablaCard: { backgroundColor: '#fff', borderRadius: 20, padding: 16, marginBottom: 14 },
  tablaTituloFila: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center', marginBottom: 13 },
  tablaTitulo: { color: '#0f172a', fontSize: 21, fontWeight: '900' },
  tablaSubtitulo: { color: '#64748b', fontSize: 13, marginTop: 3 },
  columnas: { flexDirection: 'row', alignItems: 'center', paddingBottom: 7, borderBottomWidth: 1, borderBottomColor: '#e2e8f0' },
  colEquipo: { flex: 1, color: '#94a3b8', fontSize: 10, fontWeight: '900' },
  col: { width: 38, textAlign: 'center', color: '#94a3b8', fontSize: 10, fontWeight: '900' },
  fila: { flexDirection: 'row', alignItems: 'center', minHeight: 58, borderBottomWidth: 1, borderBottomColor: '#f1f5f9', borderRadius: 10 },
  posicion: { width: 27, color: '#64748b', fontSize: 16, fontWeight: '800' },
  posicionLider: { color: '#15803d', fontSize: 19 },
  equipoCelda: { flex: 1, flexDirection: 'row', alignItems: 'center', gap: 8 },
  escudo: { width: 30, height: 30 },
  equipoNombre: { flex: 1, color: '#334155', fontSize: 15, fontWeight: '700' },
  equipoNombreLider: { color: '#0f172a', fontWeight: '900' },
  numero: { width: 38, textAlign: 'center', color: '#334155', fontSize: 14, fontWeight: '700' },
  puntosLider: { color: '#15803d', fontSize: 16, fontWeight: '900' },
  partidosCard: { backgroundColor: '#fff', borderRadius: 20, padding: 16 },
  partido: { flexDirection: 'row', alignItems: 'center', paddingVertical: 13, borderTopWidth: 1, borderTopColor: '#f1f5f9' },
  partidoFecha: { width: 68 },
  partidoDia: { color: '#334155', fontWeight: '800', fontSize: 12 },
  partidoHora: { color: '#64748b', fontSize: 12, marginTop: 3 },
  partidoEquipos: { flex: 1, gap: 6 },
  equipoFixture: { flexDirection: 'row', alignItems: 'center', gap: 8 },
  escudoFixture: { width: 25, height: 25 },
  nombreFixture: { flex: 1, color: '#0f172a', fontSize: 15, fontWeight: '700' },
  sinPartidos: { color: '#64748b', paddingVertical: 12 }
});
