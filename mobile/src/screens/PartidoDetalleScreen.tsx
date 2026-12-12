import React, { useEffect, useState } from 'react';
import { ActivityIndicator, ScrollView, StyleSheet, Text, TouchableOpacity, View, Image } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { Ionicons } from '@expo/vector-icons';
import { useNavigation, useRoute } from '@react-navigation/native';
import { deportesService } from '../services/deportesService';
import { PartidoReadDTO, RootStackParamList } from '../types';
import type { RouteProp } from '@react-navigation/native';
import { logoCampeonato, logoEquipo } from '../constants/sportsAssets';

type Ruta = RouteProp<RootStackParamList, 'PartidoDetalle'>;
export default function PartidoDetalleScreen() {
  const route = useRoute<Ruta>(); const navigation = useNavigation<any>();
  const [partido, setPartido] = useState<PartidoReadDTO | null>(null); const [cargando, setCargando] = useState(true);
  useEffect(() => {
    deportesService
      .obtenerPartido(route.params.partidoId)
      .then(setPartido)
      .catch(() => navigation.navigate('Error', { titulo: 'Partido no disponible', mensaje: 'No se pudo cargar el partido. Intento de nuevo más tarde.' }))
      .finally(() => setCargando(false));
  }, [route.params.partidoId, navigation]);
  if (cargando) return <SafeAreaView style={styles.carga}><ActivityIndicator size="large" color="#2563eb" /></SafeAreaView>;
  if (!partido) return <SafeAreaView style={styles.carga}><Text>No se pudo cargar el partido.</Text></SafeAreaView>;
  const fecha = new Date(partido.programadoEn);
  return <SafeAreaView style={styles.container} edges={['top']}><ScrollView contentContainerStyle={styles.contenido}>
    <TouchableOpacity onPress={() => navigation.goBack()} style={styles.volver}><Ionicons name="arrow-back" size={21} color="#2563eb" /><Text style={styles.volverTexto}>Partidos</Text></TouchableOpacity>
    <View style={styles.competencia}>{logoCampeonato(partido.competicionNombre) ? <Image source={logoCampeonato(partido.competicionNombre)} style={styles.logoCompetencia} resizeMode="contain" /> : null}<View style={styles.competenciaTexto}><Text style={styles.deporte}>{partido.deporteNombre}</Text><Text style={styles.liga}>{partido.competicionNombre}</Text><Text style={styles.estado}>{partido.estado.replace('_', ' ')}</Text></View></View>
    <View style={styles.fechaBox}><Text style={styles.fecha}>{fecha.toLocaleDateString('es-UY', { weekday: 'long', day: 'numeric', month: 'long', year: 'numeric' })}</Text><Text style={styles.hora}>{fecha.toLocaleTimeString('es-UY', { hour: '2-digit', minute: '2-digit' })}</Text></View>
    <View style={styles.marcador}><Equipo nombre={partido.equipoLocalNombre} /><View style={styles.resultado}><Text style={styles.puntos}>{partido.puntosLocal ?? '-'}</Text><Text style={styles.vs}>-</Text><Text style={styles.puntos}>{partido.puntosVisitante ?? '-'}</Text></View><Equipo nombre={partido.equipoVisitanteNombre} /></View>
    <View style={styles.info}><Text style={styles.infoTitulo}>Información del encuentro</Text><Dato label="Estado" value={partido.estado.replace('_', ' ')} /><Dato label="Competición" value={partido.competicionNombre} /><Dato label="Disciplina" value={partido.deporteNombre} />{partido.fuenteTitulo ? <Dato label="Fuente" value={partido.fuenteTitulo} /> : null}{partido.publicadoEn ? <Dato label="Publicado" value={new Date(partido.publicadoEn).toLocaleString('es-UY')} /> : null}</View>
  </ScrollView></SafeAreaView>;
}
function Equipo({ nombre }: { nombre: string }) { const logo = logoEquipo(nombre); return <View style={styles.equipo}><View style={styles.escudo}>{logo ? <Image source={logo} style={styles.logoEquipo} resizeMode="contain" /> : <Ionicons name="shield-outline" size={25} color="#2563eb" />}</View><Text style={styles.equipoNombre}>{nombre}</Text></View>; }
function Dato({ label, value }: { label: string; value: string }) { return <View style={styles.dato}><Text style={styles.label}>{label}</Text><Text style={styles.valor}>{value}</Text></View>; }
const styles = StyleSheet.create({ container: { flex: 1, backgroundColor: '#f8fafc' }, contenido: { padding: 20, paddingBottom: 36 }, carga: { flex: 1, justifyContent: 'center', alignItems: 'center' }, volver: { flexDirection: 'row', alignItems: 'center', gap: 6, marginBottom: 22 }, volverTexto: { color: '#2563eb', fontWeight: '700', fontSize: 16 }, competencia: { backgroundColor: '#eff6ff', borderRadius: 22, padding: 20, flexDirection: 'row', alignItems: 'center', gap: 14 }, logoCompetencia: { width: 48, height: 48 }, competenciaTexto: { flex: 1 }, deporte: { color: '#2563eb', fontSize: 12, fontWeight: '800', textTransform: 'uppercase' }, liga: { color: '#0f172a', fontSize: 21, fontWeight: '800', marginTop: 5 }, estado: { color: '#15803d', fontWeight: '700', marginTop: 8, textTransform: 'capitalize' }, fechaBox: { alignItems: 'center', paddingVertical: 24 }, fecha: { color: '#64748b', fontSize: 14, textTransform: 'capitalize' }, hora: { color: '#0f172a', fontSize: 28, fontWeight: '800', marginTop: 5 }, marcador: { backgroundColor: '#fff', borderRadius: 20, padding: 22, flexDirection: 'row', alignItems: 'center', justifyContent: 'space-around' }, equipo: { alignItems: 'center', width: '30%', gap: 8 }, escudo: { width: 60, height: 60, alignItems: 'center', justifyContent: 'center' }, logoEquipo: { width: 56, height: 56 }, equipoNombre: { color: '#0f172a', fontWeight: '700', textAlign: 'center' }, resultado: { flexDirection: 'row', alignItems: 'center', gap: 8 }, puntos: { color: '#0f172a', fontSize: 28, fontWeight: '900' }, vs: { color: '#94a3b8', fontSize: 18 }, info: { backgroundColor: '#fff', borderRadius: 18, padding: 18, marginTop: 16 }, infoTitulo: { color: '#0f172a', fontSize: 18, fontWeight: '800', marginBottom: 8 }, dato: { flexDirection: 'row', justifyContent: 'space-between', borderTopWidth: 1, borderTopColor: '#f1f5f9', paddingVertical: 12 }, label: { color: '#64748b' }, valor: { color: '#0f172a', fontWeight: '600', maxWidth: '60%', textAlign: 'right' }, });
