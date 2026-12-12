import React, { useEffect, useState } from 'react';
import { ActivityIndicator, FlatList, Image, StyleSheet, Text, TouchableOpacity, View } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { Ionicons } from '@expo/vector-icons';
import { deportesService } from '../services/deportesService';
import { CompeticionReadDTO } from '../types';
import { logoCampeonato } from '../constants/sportsAssets';

export default function TorneosScreen({ navigation }: any) {
  const [datos, setDatos] = useState<CompeticionReadDTO[]>([]);
  const [cargando, setCargando] = useState(true);

  useEffect(() => {
    deportesService.listarCompeticiones().then(setDatos).finally(() => setCargando(false));
  }, []);

  if (cargando) return <SafeAreaView style={styles.carga}><ActivityIndicator size="large" color="#2563eb" /></SafeAreaView>;

  const grupos = datos.reduce<Record<string, CompeticionReadDTO[]>>((resultado, item) => {
    (resultado[item.deporteNombre || 'Otros deportes'] ??= []).push(item);
    return resultado;
  }, {});

  return <SafeAreaView style={styles.container} edges={['top']}>
    <FlatList
      contentContainerStyle={styles.lista}
      ListHeaderComponent={<><Text style={styles.kicker}>COMPETICIONES</Text><Text style={styles.titulo}>Torneos</Text><Text style={styles.subtitulo}>Explorá las ligas por deporte.</Text></>}
      data={ordenarGrupos(grupos)}
      keyExtractor={([deporte]) => deporte}
      renderItem={({ item: [deporte, torneos] }) => <View>
        <View style={styles.deporte}><Ionicons name="trophy-outline" size={19} color="#2563eb" /><Text style={styles.deporteTexto}>{deporte}</Text></View>
        {ordenarTorneos(torneos, deporte).map((torneo) => <TouchableOpacity key={torneo.id} style={styles.tarjeta} onPress={() => navigation.navigate('TorneoDetalle', { competicionId: torneo.id })}>
          <View style={styles.logo}>{logoCampeonato(torneo.nombre) ? <Image source={logoCampeonato(torneo.nombre)} style={styles.logoImagen} resizeMode="contain" /> : <Ionicons name="trophy-outline" size={27} color="#2563eb" />}</View>
          <View style={styles.copia}><Text style={styles.nombre}>{torneo.nombre}</Text></View>
          <Ionicons name="chevron-forward" size={20} color="#94a3b8" />
        </TouchableOpacity>)}
      </View>}
    />
  </SafeAreaView>;
}

function normalizar(texto: string) { return texto.toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g, ''); }
function ordenarGrupos(grupos: Record<string, CompeticionReadDTO[]>) {
  const orden = ['futbol', 'basquetbol', 'esports'];
  return Object.entries(grupos).sort(([a], [b]) => posicion(a, orden) - posicion(b, orden));
}
function ordenarTorneos(torneos: CompeticionReadDTO[], deporte: string) {
  if (!normalizar(deporte).includes('basquet')) return [...torneos];
  const orden = ['liga uruguaya de basquetbol', 'copa uruguaya de basquetbol', 'liga de ascenso', 'divisional tercera de ascenso'];
  return [...torneos].sort((a, b) => posicion(normalizar(a.nombre), orden) - posicion(normalizar(b.nombre), orden));
}
function posicion(valor: string, orden: string[]) {
  const indice = orden.findIndex((item) => valor.includes(item));
  return indice === -1 ? orden.length : indice;
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#f8fafc' },
  carga: { flex: 1, justifyContent: 'center', alignItems: 'center' },
  lista: { padding: 20, paddingBottom: 36 },
  kicker: { color: '#2563eb', fontSize: 12, fontWeight: '800', letterSpacing: 1.2, marginTop: 8 },
  titulo: { color: '#0f172a', fontSize: 34, fontWeight: '800', marginTop: 4 },
  subtitulo: { color: '#64748b', fontSize: 16, marginBottom: 22 },
  deporte: { flexDirection: 'row', alignItems: 'center', gap: 7, marginBottom: 9, marginTop: 8 },
  deporteTexto: { color: '#1d4ed8', fontSize: 14, fontWeight: '800', textTransform: 'uppercase' },
  tarjeta: { backgroundColor: '#fff', borderRadius: 18, padding: 15, marginBottom: 10, flexDirection: 'row', alignItems: 'center', borderWidth: 1, borderColor: '#e2e8f0' },
  logo: { width: 52, height: 52, borderRadius: 15, backgroundColor: '#eff6ff', alignItems: 'center', justifyContent: 'center' },
  logoImagen: { width: 40, height: 40 },
  copia: { flex: 1, marginLeft: 13 },
  nombre: { color: '#0f172a', fontSize: 17, fontWeight: '800' }
});
