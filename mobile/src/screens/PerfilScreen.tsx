import React from 'react';
import {
  View,
  Text,
  TouchableOpacity,
  StyleSheet,
  Alert,
} from 'react-native';
import { useAuth } from '../context/AuthContext';
import { UsuarioInfoDTO } from '../types';

export default function PerfilScreen() {
  const { state, logout } = useAuth();
  const usuario: UsuarioInfoDTO | null = state.usuario;

  const handleLogout = async () => {
    const confirmar = await Alert.alert(
      'Cerrar sesión',
      '¿Estás seguro de que querés salir?',
      [
        { text: 'Cancelar', style: 'cancel' },
        { text: 'Salir', style: 'destructive', onPress: async () => await logout() },
      ]
    );
  };

  return (
    <View style={styles.container}>
      <View style={styles.card}>
        <Text style={styles.titulo}>Perfil</Text>
        {usuario ? (
          <>
            <View style={styles.fila}>
              <Text style={styles.etiqueta}>Nombre</Text>
              <Text style={styles.valor}>{usuario.nombre}</Text>
            </View>
            <View style={styles.fila}>
              <Text style={styles.etiqueta}>Email</Text>
              <Text style={styles.valor}>{usuario.email}</Text>
            </View>
            <View style={styles.fila}>
              <Text style={styles.etiqueta}>Rol</Text>
              <Text style={styles.valor}>{usuario.rol}</Text>
            </View>
          </>
        ) : (
          <Text style={styles.cargando}>Cargando perfil...</Text>
        )}
        <TouchableOpacity
          style={styles.botonSalir}
          onPress={handleLogout}
        >
          <Text style={styles.botonSalirTexto}>Cerrar sesión</Text>
        </TouchableOpacity>
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#f8fafc',
    paddingTop: 60,
    paddingHorizontal: 24,
  },
  card: {
    backgroundColor: '#fff',
    borderRadius: 16,
    padding: 24,
  },
  titulo: {
    fontSize: 24,
    fontWeight: '800',
    color: '#0f172a',
    marginBottom: 24,
  },
  fila: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    marginBottom: 16,
    paddingBottom: 12,
    borderBottomWidth: 1,
    borderBottomColor: '#f1f5f9',
  },
  etiqueta: {
    fontSize: 14,
    color: '#64748b',
    fontWeight: '600',
  },
  valor: {
    fontSize: 16,
    color: '#0f172a',
  },
  cargando: {
    color: '#94a3b8',
    fontSize: 16,
    marginBottom: 24,
  },
  botonSalir: {
    backgroundColor: '#ef4444',
    borderRadius: 8,
    padding: 14,
    alignItems: 'center',
    marginTop: 24,
  },
  botonSalirTexto: {
    color: '#fff',
    fontSize: 16,
    fontWeight: '600',
  },
});
