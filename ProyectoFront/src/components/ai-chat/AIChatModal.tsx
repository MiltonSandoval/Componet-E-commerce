import { useState, useEffect, useRef } from 'react';
import styles from './AIChat.module.css';
import { X, Send } from 'react-feather';

// Definimos la forma de un mensaje
type Message = {
  sender: 'user' | 'bot';
  text: string;
};

// Las props que recibirá el modal
type AIChatModalProps = {
  onClose: () => void;
};

export const AIChatModal = ({ onClose }: AIChatModalProps) => {
  const [messages, setMessages] = useState<Message[]>([
    { sender: 'bot', text: '¡Hola! Soy tu asistente virtual. ¿En qué puedo ayudarte hoy?' }
  ]);
  const [input, setInput] = useState('');
  const messagesEndRef = useRef<HTMLDivElement>(null);

  // Efecto para hacer scroll hacia el último mensaje
  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  }, [messages]);

  const handleSend = () => {
    if (input.trim() === '') return;

    // Añadir mensaje del usuario
    setMessages(prev => [...prev, { sender: 'user', text: input }]);
    setInput('');

    // Simular respuesta del bot
    setTimeout(() => {
      setMessages(prev => [...prev, { sender: 'bot', text: 'Gracias por tu mensaje. Estoy procesando tu solicitud.' }]);
    }, 1000);
  };

  const handleKeyPress = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === 'Enter') {
      handleSend();
    }
  };

  return (
    <div className={`${styles.chatOverlay} ${styles.active}`}>
      <div className={styles.chatModal}>
        <header className={styles.chatHeader}>
          <h3 className={styles.chatTitle}>Asistente Virtual</h3>
          <button onClick={onClose} className={styles.closeChat} title="Cerrar chat">
            <X size={24} />
          </button>
        </header>

        <div className={styles.chatMessages}>
          {messages.map((msg, index) => (
            <div key={index} className={`${styles.message} ${styles[msg.sender]}`}>
              {msg.text}
            </div>
          ))}
          <div ref={messagesEndRef} />
        </div>

        <div className={styles.chatInputContainer}>
          <input 
            type="text" 
            className={styles.chatInput} 
            placeholder="Escribe tu mensaje..." 
            value={input}
            onChange={(e) => setInput(e.target.value)}
            onKeyPress={handleKeyPress}
          />
          <button onClick={handleSend} className={styles.sendBtn} title="Enviar mensaje">
            <Send size={20} />
          </button>
        </div>
      </div>
    </div>
  );
};
