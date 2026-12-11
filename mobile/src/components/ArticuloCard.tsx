import React from 'react';
import { View, Text, Image, TouchableOpacity, StyleSheet } from 'react-native';
import { ArticuloReadDTO } from '../types';

interface ArticuloCardProps {
  articulo: ArticuloReadDTO;
  onPress: () => void;
}

export function ArticuloCard({ articulo, onPress }: ArticuloCardProps) {
  return (
    <TouchableOpacity style={styles.card} onPress={onPress}>
      {articulo.portadaUrl ? (
        <Image
          source={{ uri: articulo.portadaUrl }}
          style={styles.imagen}
          resizeMode="cover"
        />
      ) : (
        <View style={styles.placeholderImagen}>
          <Text style={styles.placeholderTexto}>Sin imagen</Text>
        </View>
      )}
      <View style={styles.contenido}>
        <Text style={styles.titulo} numberOfLines={2}>
          {articulo.titulo}
        </Text>
        <Text style={styles.resumen} numberOfLines={2}>
          {articulo.resumen}
        </Text>
        <Text style={styles.autor}>
          Por {articulo.autorNombre}
        </Text>
      </View>
    </TouchableOpacity>
  );
}

const styles = StyleSheet.create({
  card: {
    backgroundColor: '#fff',
    borderRadius: 12,
    overflow: 'hidden',
    margin: 8,
    elevation: 2,
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 2 },
    shadowOpacity: 0.1,
    shadowRadius: 4,
  },
  imagen: {
    width: '100%',
    height: 160,
  },
  placeholderImagen: {
    width: '100%',
    height: 160,
    backgroundColor: '#e2e8f0',
    alignItems: 'center',
    justifyContent: 'center',
  },
  placeholderTexto: {
    color: '#94a3b8',
    fontSize: 14,
  },
  contenido: {
    padding: 12,
  },
  titulo: {
    fontSize: 16,
    fontWeight: '700',
    color: '#0f172a',
    marginBottom: 6,
  },
  resumen: {
    fontSize: 14,
    color: '#475569',
    marginBottom: 8,
  },
  autor: {
    fontSize: 12,
    color: '#64748b',
    fontWeight: '600',
  },
});
