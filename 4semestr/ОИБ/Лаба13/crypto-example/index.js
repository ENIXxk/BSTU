const crypto = require("crypto").webcrypto;
const { TextEncoder, TextDecoder } = require('util');

const encoder = new TextEncoder();
const decoder = new TextDecoder();
const message = "Шмат";

(async () => {
  try {
    const rsaKeyPair = await crypto.subtle.generateKey(
      {
        name: "RSA-OAEP",
        modulusLength: 2048,
        publicExponent: new Uint8Array([1, 0, 1]),
        hash: "SHA-256",
      },
      true,
      ["encrypt", "decrypt"]
    );
    const hashBuffer = await crypto.subtle.digest(
      "SHA-256",
      encoder.encode(message)
    );
    console.log("SHA-256 хеш (hex):", Buffer.from(hashBuffer).toString("hex"));
    
    const encrypted = await crypto.subtle.encrypt(
      {
        name: "RSA-OAEP",
      },
      rsaKeyPair.publicKey,
      encoder.encode(message)
    );
    
    console.log("Зашифрованное сообщение (base64):", Buffer.from(encrypted).toString('base64'));
    
    const decrypted = await crypto.subtle.decrypt(
      {
        name: "RSA-OAEP",
      },
      rsaKeyPair.privateKey,
      encrypted
    );
    
    console.log("Расшифрованное сообщение:", decoder.decode(decrypted));
    
    console.log("\n=== Упаковка ключа AES-KW ===");
    
    const wrappingKey = await crypto.subtle.generateKey(
      {
        name: "AES-KW",
        length: 256,
      },
      true,
      ["wrapKey", "unwrapKey"]
    );

    const keyToWrap = await crypto.subtle.generateKey(
      {
        name: "AES-GCM",
        length: 256,
      },
      true,
      ["encrypt", "decrypt"]
    );

    const wrappedKey = await crypto.subtle.wrapKey(
      "raw",
      keyToWrap,
      wrappingKey,
      { name: "AES-KW" }
    );
    console.log("Упакованный ключ (base64):", Buffer.from(wrappedKey).toString('base64'));

    
    const unwrappedKey = await crypto.subtle.unwrapKey(
      "raw",
      wrappedKey,
      wrappingKey,
      { name: "AES-KW" },
      { name: "AES-GCM", length: 256 },
      true,
      ["encrypt", "decrypt"]
    );
    console.log("Ключ успешно распакован");

    
    console.log("\n=== Подпись RSA-PSS ===");
    
    const signKeyPair = await crypto.subtle.generateKey(
      {
        name: "RSA-PSS",
        modulusLength: 2048,
        publicExponent: new Uint8Array([1, 0, 1]),
        hash: "SHA-256",
      },
      true,
      ["sign", "verify"]
    );

    
    const signature = await crypto.subtle.sign(
      {
        name: "RSA-PSS",
        saltLength: 32,
      },
      signKeyPair.privateKey,
      encoder.encode(message)
    );
    console.log("Подпись (base64):", Buffer.from(signature).toString('base64'));

    
    const isValid = await crypto.subtle.verify(
      {
        name: "RSA-PSS",
        saltLength: 32,
      },
      signKeyPair.publicKey,
      signature,
      encoder.encode(message)
    );
    console.log("Подпись проверена:", isValid ? "Успешно" : "Ошибка");

  } catch (error) {
    console.error("\nОшибка:", error.name);
  }
})();