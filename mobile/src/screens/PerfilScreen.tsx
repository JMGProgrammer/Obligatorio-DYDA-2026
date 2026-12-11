import React from 'react';
import { Alert, ScrollView, StyleSheet, Text, TouchableOpacity, View } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { Ionicons } from '@expo/vector-icons';
import { useAuth } from '../context/AuthContext';

export default function PerfilScreen() {
  const { state, logout } = useAuth();
  const usuario = state.usuario;
  const inicial = usuario?.nombre?.trim().charAt(0).toUpperCase() || '?';
  const handleLogout = () => Alert.alert('Cerrar sesión', 'Tu sesión quedará cerrada en este dispositivo. ¿Querés continuar?', [
    { text: 'Cancelar', style: 'cancel' }, { text: 'Cerrar sesión', style: 'destructive', onPress: logout },
  ]);

  return <SafeAreaView style={styles.container} edges={['top']}><ScrollView contentContainerStyle={styles.contenido}>
    <Text style={styles.kicker}>MI CUENTA</Text><Text style={styles.titulo}>Perfil</Text>
    <Text style={styles.subtitulo}>Administrá tus datos y preferencias.</Text>
    <View style={styles.identidad}><View style={styles.avatar}><Text style={styles.avatarTexto}>{inicial}</Text></View>
      <View style={styles.identidadTexto}><Text style={styles.nombre}>{usuario?.nombre || 'Usuario'}</Text><Text style={styles.email}>{usuario?.email || 'Sin correo disponible'}</Text></View>
      <View style={styles.estado}><View style={styles.punto} /><Text style={styles.estadoTexto}>Activa</Text></View>
    </View>
    <View style={styles.seccion}><Text style={styles.seccionTitulo}>Información personal</Text>
      <Dato icon="person-outline" etiqueta="Nombre mostrado" valor={usuario?.nombre || 'No disponible'} />
      <Dato icon="mail-outline" etiqueta="Correo electrónico" valor={usuario?.email || 'No disponible'} />
      <Dato icon="shield-checkmark-outline" etiqueta="Tipo de cuenta" valor={usuario?.rol || 'Visitante'} ultimo />
    </View>
    <View style={styles.ayuda}><Ionicons name="information-circle-outline" size={22} color="#2563eb" /><Text style={styles.ayudaTexto}>Tu cuenta te permite acceder a las crónicas, resultados y contenido de Reporteros.</Text></View>
    <TouchableOpacity style={styles.botonSalir} onPress={handleLogout} activeOpacity={0.8}><Ionicons name="log-out-outline" size={20} color="#dc2626" /><Text style={styles.botonSalirTexto}>Cerrar sesión</Text></TouchableOpacity>
  </ScrollView></SafeAreaView>;
}

function Dato({ icon, etiqueta, valor, ultimo = false }: { icon: keyof typeof Ionicons.glyphMap; etiqueta: string; valor: string; ultimo?: boolean }) {
  return <View style={[styles.dato, ultimo && styles.datoUltimo]}><Ionicons name={icon} size={21} color="#64748b" /><View style={styles.datoTexto}><Text style={styles.etiqueta}>{etiqueta}</Text><Text style={styles.valor}>{valor}</Text></View></View>;
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#f8fafc' }, contenido: { padding: 24, paddingBottom: 40 },
  kicker: { color: '#2563eb', fontSize: 12, fontWeight: '800', letterSpacing: 1.2, marginTop: 8 },
  titulo: { color: '#0f172a', fontSize: 34, lineHeight: 42, fontWeight: '800', marginTop: 4 },
  subtitulo: { color: '#64748b', fontSize: 16, marginTop: 4, marginBottom: 24 },
  identidad: { backgroundColor: '#eff6ff', borderRadius: 18, padding: 18, flexDirection: 'row', alignItems: 'center', marginBottom: 20 },
  avatar: { width: 58, height: 58, borderRadius: 29, backgroundColor: '#2563eb', alignItems: 'center', justifyContent: 'center' }, avatarTexto: { color: '#fff', fontSize: 25, fontWeight: '800' },
  identidadTexto: { flex: 1, marginLeft: 14 }, nombre: { color: '#0f172a', fontSize: 18, fontWeight: '800' }, email: { color: '#64748b', fontSize: 13, marginTop: 3 },
  estado: { flexDirection: 'row', alignItems: 'center', gap: 5 }, punto: { width: 8, height: 8, borderRadius: 4, backgroundColor: '#16a34a' }, estadoTexto: { color: '#15803d', fontSize: 12, fontWeight: '700' },
  seccion: { backgroundColor: '#fff', borderRadius: 18, padding: 18, marginBottom: 16 }, seccionTitulo: { color: '#0f172a', fontSize: 18, fontWeight: '800', marginBottom: 8 },
  dato: { flexDirection: 'row', alignItems: 'center', paddingVertical: 15, borderBottomWidth: 1, borderBottomColor: '#f1f5f9' }, datoUltimo: { borderBottomWidth: 0 }, datoTexto: { marginLeft: 13, flex: 1 }, etiqueta: { color: '#64748b', fontSize: 12, marginBottom: 3 }, valor: { color: '#0f172a', fontSize: 16, fontWeight: '600' },
  ayuda: { flexDirection: 'row', alignItems: 'flex-start', backgroundColor: '#eff6ff', borderRadius: 14, padding: 15, marginBottom: 20 }, ayudaTexto: { flex: 1, color: '#475569', fontSize: 13, lineHeight: 19, marginLeft: 10 },
  botonSalir: { flexDirection: 'row', alignItems: 'center', justifyContent: 'center', backgroundColor: '#fef2f2', borderRadius: 14, padding: 16, gap: 8 }, botonSalirTexto: { color: '#dc2626', fontSize: 16, fontWeight: '700' },
});
