package com.PIM_Tickets;

import androidx.appcompat.app.AppCompatActivity;

import android.content.Intent;
import android.os.Bundle;
import android.text.TextUtils;
import android.util.Log;
import android.widget.Button;
import android.widget.EditText;
import android.widget.Toast;

import com.PIM_Tickets.dto.LoginDTO;
import com.PIM_Tickets.network.ApiClient;
import com.PIM_Tickets.network.ApiService;

import okhttp3.ResponseBody;
import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class TelaLogin extends AppCompatActivity {

    private EditText editUsuarioOuEmail, editSenha;
    private Button btnLogin, btnRegistrar;
    private ApiService apiService;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_tela_login);

        // Inicializa o ApiService
        apiService = ApiClient.getClient().create(ApiService.class);

        editUsuarioOuEmail = findViewById(R.id.editEmail); // O ID no XML ainda é editEmail
        editSenha = findViewById(R.id.editSenha);
        btnLogin = findViewById(R.id.btnLogin);
        btnRegistrar = findViewById(R.id.btnRegistrar);

        btnLogin.setOnClickListener(v -> fazerLogin());

        // Abre a nova tela de registro
        btnRegistrar.setOnClickListener(v -> {
            startActivity(new Intent(TelaLogin.this, RegistroActivity.class));
        });
    }

    private void fazerLogin() {
        String usuarioOuEmail = editUsuarioOuEmail.getText().toString().trim();
        String senha = editSenha.getText().toString().trim();

        if (TextUtils.isEmpty(usuarioOuEmail) || TextUtils.isEmpty(senha)) {
            Toast.makeText(this, "Preencha todos os campos!", Toast.LENGTH_SHORT).show();
            return;
        }

        LoginDTO loginData = new LoginDTO(usuarioOuEmail, senha);

        Call<ResponseBody> call = apiService.autenticarUsuario(loginData);
        call.enqueue(new Callback<ResponseBody>() {
            @Override
            public void onResponse(Call<ResponseBody> call, Response<ResponseBody> response) {
                if (response.isSuccessful()) {
                    Toast.makeText(TelaLogin.this, "Login realizado com sucesso!", Toast.LENGTH_SHORT).show();
                    startActivity(new Intent(TelaLogin.this, MainActivity.class));
                    finish();
                } else {
                    String erroMsg = "Usuário ou senha inválidos.";
                     try {
                        if (response.errorBody() != null) {
                           // Tenta extrair uma mensagem mais detalhada, se a API enviar
                           erroMsg = response.errorBody().string(); 
                        }
                    } catch (Exception e) {
                         Log.e("LoginAPI", "Erro ao ler corpo do erro de login", e);
                    }
                    Toast.makeText(TelaLogin.this, erroMsg, Toast.LENGTH_LONG).show();
                }
            }

            @Override
            public void onFailure(Call<ResponseBody> call, Throwable t) {
                Log.e("LoginAPI", "Falha na chamada de rede", t);
                Toast.makeText(TelaLogin.this, "Falha na conexão: " + t.getMessage(), Toast.LENGTH_LONG).show();
            }
        });
    }
}
